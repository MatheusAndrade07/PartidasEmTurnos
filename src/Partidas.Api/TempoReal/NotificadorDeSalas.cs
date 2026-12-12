using Microsoft.AspNetCore.SignalR;

namespace Partidas.Api.TempoReal;

public sealed class NotificadorDeSalas(IHubContext<PartidasHub, IClientePartida> hub, ILogger<NotificadorDeSalas> logger)
{
    public async Task NotificarAlteracao(Guid salaId)
    {
        try
        {
            await hub.Clients.Group(salaId.ToString()).SalaAlterada(salaId);
        }
        catch (Exception erro)
        {
            logger.LogWarning(erro, "Falha ao notificar os participantes da sala {SalaId}.", salaId);
        }
    }
}
