using Microsoft.AspNetCore.SignalR;
using Partidas.Api.Persistencia;

namespace Partidas.Api.TempoReal;

public interface IClientePartida
{
    Task SalaAlterada(Guid salaId);
}

public sealed class PartidasHub(PartidasContexto banco) : Hub<IClientePartida>
{
    public async Task AcompanharSala(Guid salaId, string chave)
    {
        var cancelamento = Context.ConnectionAborted;
        var simbolo = await banco.ObterSimboloDoJogador(salaId, chave, cancelamento);
        if (simbolo is null)
            throw new HubException("Chave inválida para esta sala.");

        await Groups.AddToGroupAsync(Context.ConnectionId, salaId.ToString(), cancelamento);
    }
}
