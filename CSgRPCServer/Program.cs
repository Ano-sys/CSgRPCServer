// used for understanding how to use gRPC in C#
// https://github.com/RanjanPM/GrpcExample.git

using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Protos;

namespace CSgRPCServer;

internal sealed class SimpleCommunicationServiceImpl : SimpleCommunicationService.SimpleCommunicationServiceBase
{
    public override Task<Empty> SendMessage(MessageRequest request, ServerCallContext context)
    {
        Console.WriteLine($"Client: {context.Peer}\nMessage: {request.Message}\n");
        return Task.FromResult(new Empty());
    }
}

internal static class ParseConnection
{
    public static string Parse(string host, int port) => $"{host}:{port}";
}

internal sealed class RPCServer
{
    private readonly Server server;

    public RPCServer(string host, int port)
    {
        server = new Server
        {
            Services = { SimpleCommunicationService.BindService(new SimpleCommunicationServiceImpl()) },
            Ports = { new ServerPort(host, port, ServerCredentials.Insecure) }
        };
    }

    public void Start() => server.Start();

    public Task StopAsync() => server.ShutdownAsync();
}

internal static class Program
{
    public static async Task Main()
    {
        var host = "localhost";
        var port = 7156;
        var server = new RPCServer(host, port);
        server.Start();

        Console.WriteLine($"gRPC Server läuft auf {ParseConnection.Parse(host, port)}. Enter zum Beenden.");
        Console.ReadLine();

        await server.StopAsync();
    }
}