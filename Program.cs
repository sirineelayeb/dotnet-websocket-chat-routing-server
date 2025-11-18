// Program.cs
using Microsoft.AspNetCore.Builder;
using WebSocketServer.Web.Application.Services;
using WebSocketServer.Web.Infrastructure.Communication;
using WebSocketServer.Web.Infrastructure.Middleware;
using WebSocketServer.Web.Models.Domain.Services;
using WebSocketServerSolution_sirine.Applications;

var builder = WebApplication.CreateBuilder(args);

// DI
builder.Services.AddSingleton<IWebSocketConnectionManager, WebSocketConnectionManager>();
builder.Services.AddScoped<IChatRoutingService, ChatRoutingService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
});

app.Map("/ws", wsApp =>
{
    // Pass IServiceProvider to middleware
    wsApp.UseMiddleware<WebSocketServerMiddleware>();
});

var port = app.Urls.FirstOrDefault()?.Split(':').Last() ?? "5042";
Console.WriteLine($"WebSocket server → ws://localhost:{port}/ws");
Console.WriteLine($"HTML client    → http://localhost:{port}/index.html");

app.Run();