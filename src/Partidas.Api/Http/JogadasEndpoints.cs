using Microsoft.EntityFrameworkCore;
using Partidas.Api.TempoReal;
using Partidas.Api.Persistencia;

namespace Partidas.Api.Http;

public sealed record Jogada(int Casa);

public static class JogadasEndpoints
{
    public static async Task<IResult> Jogar(Guid id, Jogada jogada, HttpRequest requisicao,
        PartidasContexto banco, NotificadorDeSalas notificador, CancellationToken cancelamento)
    {
        var chave = requisicao.Headers["X-Chave-Jogador"].ToString();
        var simbolo = await banco.ObterSimboloDoJogador(id, chave, cancelamento);
        if (simbolo is null)
            return Results.Unauthorized();

        var sala = await banco.Salas.FindAsync([id], cancelamento);
        if (sala is null)
            return Results.NotFound();

        try
        {
            sala.Jogar(simbolo.Value, jogada.Casa);
        }
        catch (ArgumentOutOfRangeException erro)
        {
            return Results.BadRequest(erro.Message);
        }
        catch (InvalidOperationException erro)
        {
            return Results.Conflict(erro.Message);
        }

        try
        {
            await banco.SaveChangesAsync(cancelamento);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Results.Conflict("A partida mudou. Consulte a sala antes de jogar novamente.");
        }

        await notificador.NotificarAlteracao(id);
        return Results.Ok(sala);
    }
}
