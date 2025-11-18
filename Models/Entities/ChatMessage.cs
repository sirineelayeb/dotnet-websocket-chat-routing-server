using WebSocketServerSolution_sirine.Models.ValueObjects;

namespace WebSocketServerSolution_sirine.Models.Entities
{
    public record ChatMessage(
        ConnectionId From,
        ConnectionId? To,
        string Text);
}