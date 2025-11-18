using Microsoft.AspNetCore.Http;
using System.Net.WebSockets;
using System.Text.Json;
using WebSocketServer.Web.Application.Services;
using WebSocketServer.Web.Models.Domain.Services;
using WebSocketServerSolution_sirine.Models.Entities;
using WebSocketServerSolution_sirine.Models.ValueObjects;

namespace WebSocketServer.Web.Infrastructure.Middleware;

public class WebSocketServerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IWebSocketConnectionManager _manager;
    private readonly IServiceProvider _serviceProvider; 

    public WebSocketServerMiddleware(
        RequestDelegate next,
        IWebSocketConnectionManager manager,
        IServiceProvider serviceProvider) 
    {
        _next = next;
        _manager = manager;
        _serviceProvider = serviceProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            await _next(context);
            return;
        }

        using var scope = _serviceProvider.CreateScope();
        var chatService = scope.ServiceProvider.GetRequiredService<IChatRoutingService>();

        var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        var connId = _manager.Add(webSocket);
        await SendConnIdAsync(webSocket, connId);

        await _manager.SendToAsync(connId, "You are now connected! (Private from server)", context.RequestAborted);
        await ReceiveLoop(webSocket, connId, chatService, context.RequestAborted);

    }

    private static async Task SendConnIdAsync(WebSocket ws, ConnectionId id)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(new { ConnId = id.Value });
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        await ws.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
    }

    private async Task ReceiveLoop(WebSocket ws, ConnectionId myId, IChatRoutingService chatService, CancellationToken ct)
    {
        var buffer = new byte[1024 * 4];
        while (!ct.IsCancellationRequested)
        {
            var result = await ws.ReceiveAsync(buffer, ct);
            
            if (result.MessageType == WebSocketMessageType.Close) break;

            if (result.MessageType == WebSocketMessageType.Text)
            {
                var json = System.Text.Encoding.UTF8.GetString(buffer, 0, result.Count);
                var payload = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(json);
                var toStr = payload.TryGetProperty("To", out var t) ? t.GetString() : null;
                var text = payload.GetProperty("Message").GetString() ?? "";

                var toId = string.IsNullOrWhiteSpace(toStr)
                    ? null
                    : ConnectionId.TryParse(toStr, out var id) ? id : null;

                var message = new ChatMessage(myId, toId, text);
                await chatService.RouteAsync(message, ct);
            }
        }

        _manager.Remove(myId);
    }
}