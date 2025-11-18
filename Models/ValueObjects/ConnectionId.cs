using System;

namespace WebSocketServerSolution_sirine.Models.ValueObjects
{
    public record ConnectionId(string Value)
    {
        public static ConnectionId New() => new(Guid.NewGuid().ToString());

        public static bool TryParse(string? s, out ConnectionId? id)
        {
            if (Guid.TryParse(s, out _))
            {
                id = new ConnectionId(s!);
                return true;
            }

            id = null;
            return false;
        }
    }
}