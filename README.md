# .NET WebSocket Chat Routing Server

A clean and extensible **.NET WebSocket Server** demonstrating how to:
- manage client connections,
- handle WebSocket middleware,
- route chat messages using **unicast** or **broadcast** logic,
- structure a backend using domain entities and value objects.

This project is ideal for learning WebSocket architecture, async flows, and clean service-based design in .NET.

---

## 🚀 Features

### ✔️ WebSocket Middleware  
Handles incoming WebSocket requests, accepts connections, assigns unique IDs, and starts a receive loop.

### ✔️ Connection Manager  
Stores all client sockets in a thread-safe `ConcurrentDictionary<ConnectionId, WebSocket>`.

### ✔️ Chat Routing Service  
Automatically detects:
- **Unicast**: send to one target  
- **Broadcast**: send to all connected sockets  

### ✔️ JSON Messaging  
Messages follow a consistent structure:
```json
{
  "From": "connection-id",
  "To": "optional-target-id",
  "Message": "text content"
}
