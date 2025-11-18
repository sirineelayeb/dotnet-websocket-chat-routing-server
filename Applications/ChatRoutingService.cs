using System.Net.WebSockets;
using WebSocketServer.Web.Application.Services;
using WebSocketServer.Web.Models.Domain.Services;
using WebSocketServerSolution_sirine.Models.Entities;

namespace WebSocketServerSolution_sirine.Applications
{
    public class ChatRoutingService : IChatRoutingService
    {
        private readonly IWebSocketConnectionManager _manager;
        public ChatRoutingService(IWebSocketConnectionManager manager) => _manager = manager;
        public async Task RouteAsync(ChatMessage msg, CancellationToken ct)
        {
            // UNICAST: If "To" is not null → find that client
            if (msg.To is not null &&
                _manager.GetById(msg.To) is { State: WebSocketState.Open } target)
            {
                await SendAsync(target, msg, ct);  // SEND TO ONE ONLY
                return; // STOP HERE — no broadcast
            }

            // BROADCAST: If no "To" or target not found
            Console.WriteLine("BroadCast...");
            foreach (var kvp in _manager.GetAll())
            {
                if (kvp.Value.State == WebSocketState.Open)
                    await SendAsync(kvp.Value, msg, ct);
            }
        }
        private static async Task SendAsync(WebSocket ws, ChatMessage msg, CancellationToken ct)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(new
            {
                From = msg.From.Value,
                To = msg.To?.Value,
                Message = msg.Text
            });
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            await ws.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
        }
    }
}