using System.Collections.Concurrent;
using System.Net.WebSockets;
using WebSocketServerSolution_sirine.Models.ValueObjects;

namespace WebSocketServer.Web.Models.Domain.Services;

public interface IWebSocketConnectionManager
{
    ConnectionId Add(WebSocket socket);
    void Remove(ConnectionId id);
    WebSocket? GetById(ConnectionId id);
    WebSocket? GetBySocket(WebSocket socket);
    IReadOnlyDictionary<ConnectionId, WebSocket> GetAll();

    ConcurrentDictionary<ConnectionId, WebSocket> GetAllSockets();
    // NEW: Send from server
    Task SendToAsync(ConnectionId to, string message, CancellationToken ct);
}