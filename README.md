# CSgRPCServer - Detailed Explanation

## Preliminary Info
This project is part of [CSgRPCService](https://github.com/Ano-sys/CSgRPCService.git).

## Description
The server hosts the RPC service `SimpleCommunicationService`, receives messages from the [client](https://github.com/Ano-sys/CSgRPCClient.git), and writes them to the console.

## Purpose of the Server

The server demonstrates how a C# service:

- implements a service defined in a proto file,
- listens on a port (`localhost:7156`),
- processes incoming requests,
- and shuts down in a controlled way.

In its current state, the server logic is intentionally simple: receive and print a message.

---

## Relevant Files

- `CSgRPCServer/Program.cs`  
  Contains the service implementation, server setup, start, and stop logic.

- `../Protos/SimpleCommunication.proto`  
  Defines the service contract (`SendMessage`).

- `CSgRPCServer/obj/.../SimpleCommunication.cs` and `SimpleCommunicationGrpc.cs`  
  Generated types from the proto file.

---

## Code Structure in Detail

## 1) Service Implementation: `SimpleCommunicationServiceImpl`

```csharp
internal sealed class SimpleCommunicationServiceImpl : SimpleCommunicationService.SimpleCommunicationServiceBase
{
    public override Task<Empty> SendMessage(MessageRequest request, ServerCallContext context)
    {
        Console.WriteLine($"Client: {context.Peer}\nMessage: {request.Message}\n");
        return Task.FromResult(new Empty());
    }
}
```

Purpose:

- Inherits from the generated service base type.
- Overrides the RPC method `SendMessage`.
- Writes sender info (`context.Peer`) and the message (`request.Message`) to the console.
- Returns an empty success result (`Empty`).

## 2) `ParseConnection`

```csharp
internal static class ParseConnection
{
    public static string Parse(string host, int port) => $"{host}:{port}";
}
```

Purpose:

- Builds the display value for host:port, e.g. `localhost:7156`.
- Used for the status message when the server starts.

## 3) `RPCServer`

### Constructor

```csharp
public RPCServer(string host, int port)
{
    server = new Server
    {
        Services = { SimpleCommunicationService.BindService(new SimpleCommunicationServiceImpl()) },
        Ports = { new ServerPort(host, port, ServerCredentials.Insecure) }
    };
}
```

Purpose:

- Registers the service (`BindService`).
- Opens the specified port.
- Uses unencrypted credentials (`Insecure`) for local demo scenarios.

### Lifecycle

```csharp
public void Start() => server.Start();
public Task StopAsync() => server.ShutdownAsync();
```

- `Start`: Begins listening on the port.
- `StopAsync`: Shuts down the server cleanly.

## 4) `Program.Main`

Flow:

1. Sets `host = "localhost"`, `port = 7156`.
2. Creates and starts `RPCServer`.
3. Writes a status message to the console.
4. Waits for Enter.
5. Executes `ShutdownAsync()`.

This results in a controlled, simple server lifecycle for tests.

---

## Runtime Behavior

- As long as the server is running, clients can call `SendMessage`.
- Every received message is shown immediately in the server console.
- After pressing Enter, the server shuts down cleanly.

---

## Start the Server

From the workspace root:

```powershell
dotnet run --project .\csgrpcserver\CSgRPCServer\CSgRPCServer.csproj
```

After that, the client can send messages to `localhost:7156`.

---

## Typical Server Extensions

Useful next steps:

1. **Enable TLS** (instead of `Insecure`) for real environments.
2. **Validate** incoming data (e.g. empty/oversized payloads).
3. Capture **logging/tracing** in a structured way.
4. Handle **graceful shutdown on signals** (`Ctrl+C`) robustly.
5. Add **more RPC methods** (request/response, streaming).

---

## Short Conclusion

This server is a compact, understandable foundation for gRPC in C#: implement a service, expose a port, process requests, and stop cleanly. Ideal as a starting point for real service architectures.
