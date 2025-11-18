using System.Collections.Concurrent;
using System.Net.WebSockets;
using WebSocketServer.Web.Models.Domain.Services;
using WebSocketServerSolution_sirine.Models.ValueObjects;

namespace WebSocketServer.Web.Infrastructure.Communication;

public class WebSocketConnectionManager : IWebSocketConnectionManager
{
    private readonly ConcurrentDictionary<ConnectionId, WebSocket> _sockets = new();

    public ConnectionId Add(WebSocket socket)
    {
        var id = ConnectionId.New();
        _sockets[id] = socket;
        return id;
    }

    public void Remove(ConnectionId id) => _sockets.TryRemove(id, out _);

    public WebSocket? GetById(ConnectionId id) =>
        _sockets.TryGetValue(id, out var ws) ? ws : null;

    public WebSocket? GetBySocket(WebSocket socket) =>
        _sockets.FirstOrDefault(kvp => kvp.Value == socket).Value;

    public ConcurrentDictionary<ConnectionId, WebSocket> GetAllSockets() => _sockets;

    public IReadOnlyDictionary<ConnectionId, WebSocket> GetAll() => _sockets;
    public async Task SendToAsync(ConnectionId to, string message, CancellationToken ct)
    {
        if (_sockets.TryGetValue(to, out var ws) && ws.State == WebSocketState.Open)
        {
            var payload = new { From = "SERVER", Message = message };
            var json = System.Text.Json.JsonSerializer.Serialize(payload);
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            await ws.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
        }
    }
}