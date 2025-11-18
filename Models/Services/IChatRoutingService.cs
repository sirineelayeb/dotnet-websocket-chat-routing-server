using WebSocketServerSolution_sirine.Models.Entities;

namespace WebSocketServer.Web.Application.Services;

public interface IChatRoutingService
{
    Task RouteAsync(ChatMessage message, CancellationToken ct);
}