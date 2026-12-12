using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Partidas.Api.Dominio;
using Partidas.Api.Persistencia;
using Partidas.Api.TempoReal;

namespace Partidas.Api.Http;

public sealed record Inscricao(string Apelido);

public static class SalasEndpoints
{
    public static void MapearSalas(this WebApplication api)
    {
        var salas = api.MapGroup("/salas");
        salas.MapPost("/", Criar);
        salas.MapGet("/{id:guid}", Consultar);
        salas.MapPost("/{id:guid}/convidado", Entrar);
        salas.MapPost("/{id:guid}/jogadas", JogadasEndpoints.Jogar);
    }

    private static async Task<IResult> Criar(Inscricao inscricao, HttpResponse resposta, PartidasContexto banco, CancellationToken cancelamento)
    {
        Sala sala;
        try
        {
            sala = Sala.Criar(inscricao.Apelido);
        }
        catch (ArgumentException erro)
        {
            return Results.BadRequest(erro.Message);
        }

        var acesso = AcessoJogador.Emitir(sala.Id, 'X', out var chave);
        banco.Acessos.Add(acesso);
        banco.Salas.Add(sala);
        await banco.SaveChangesAsync(cancelamento);
        EntregarChave(resposta, chave);
        return Results.Created($"/salas/{sala.Id}", sala);
    }

    private static async Task<IResult> Consultar(Guid id, PartidasContexto banco, CancellationToken cancelamento)
    {
        var sala = await banco.Salas.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id, cancelamento);
        return sala is null ? Results.NotFound() : Results.Ok(sala);
    }

    private static async Task<IResult> Entrar(Guid id, Inscricao inscricao, HttpResponse resposta, PartidasContexto banco, NotificadorDeSalas notificador, CancellationToken cancelamento)
    {
        var sala = await banco.Salas.FindAsync([id], cancelamento);
        if (sala is null)
            return Results.NotFound();

        if (!await banco.Acessos.AnyAsync(a => a.SalaId == id && a.Simbolo == 'X', cancelamento))
            return Results.Conflict("Esta sala é anterior às chaves de jogador. Crie outra para jogar.");

        try
        {
            sala.ReceberConvidado(inscricao.Apelido);
        }
        catch (ArgumentException erro)
        {
            return Results.BadRequest(erro.Message);
        }
        catch (InvalidOperationException erro)
        {
            return Results.Conflict(erro.Message);
        }

        var acesso = AcessoJogador.Emitir(sala.Id, 'O', out var chave);
        banco.Acessos.Add(acesso);
        try
        {
            await banco.SaveChangesAsync(cancelamento);
        }
        catch (DbUpdateException erro) when (erro.InnerException is SqlException { Number: 2627 or 2601 })
        {
            return Results.Conflict("Outro jogador acabou de ocupar a vaga.");
        }
        catch (DbUpdateConcurrencyException)
        {
            return Results.Conflict("Outro jogador acabou de ocupar a vaga.");
        }

        EntregarChave(resposta, chave);
        await notificador.NotificarAlteracao(id);
        return Results.Ok(sala);
    }

    private static void EntregarChave(HttpResponse resposta, string chave)
    {
        resposta.Headers["X-Chave-Jogador"] = chave;
        resposta.Headers.CacheControl = "no-store";
    }
}
