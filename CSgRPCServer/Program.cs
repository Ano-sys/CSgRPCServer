// used for understanding how to use gRPC in C#
// https://github.com/RanjanPM/GrpcExample.git

using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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

internal sealed class RPCServer : IRPCServer
{
    private readonly Server server;
    private readonly string host;
    private readonly int port;

    public RPCServer(string host, int port)
    {
        this.host = host;
        this.port = port;

        server = new Server
        {
            Services = { SimpleCommunicationService.BindService(new SimpleCommunicationServiceImpl()) },
            Ports = { new ServerPort(host, port, ServerCredentials.Insecure) }
        };
    }

    public void Start()
    {
        server.Start();
        Console.WriteLine($"gRPC server running at {ParseConnection.Parse(host, port)}. Press enter to terminate server.");
    }

    public Task StopAsync() => server.ShutdownAsync();
}

internal sealed class RPCServerUDS : IRPCServer
{
    private readonly string basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CSgRPCTemporary");
    private readonly string socketPath;

    private readonly WebApplication server;

    public RPCServerUDS() 
    {
        socketPath = Path.Combine(basePath, "rpc.sock");

        Directory.CreateDirectory(basePath);

        if (File.Exists(socketPath)) File.Delete(socketPath);

        var builder = WebApplication.CreateBuilder();

        builder.Services.AddGrpc();

        builder.WebHost.ConfigureKestrel(opts => opts.ListenUnixSocket(socketPath, ListenOptions =>
        {
            ListenOptions.Protocols = HttpProtocols.Http2;
        }));

        server = builder.Build();
        server.MapGrpcService<SimpleCommunicationServiceImpl>();
    }

    public void Start() 
    {
        server.StartAsync().GetAwaiter().GetResult();
        Console.WriteLine($"gRPC server running at socket {socketPath}. Press enter to terminate server.");
    }

    public Task StopAsync() => server.StopAsync();
}

internal interface IRPCServer
{
    void Start();
    Task StopAsync();
}

internal static class Program
{
    public static async Task Main()
    {
        bool runSelection = true;

        IRPCServer? server = null;

        while (runSelection)
        {
            Console.Write("GRPC Server Implementation\n" +
                              "1 - TCP Server\n" +
                              "2 - Unix Domain Socket Server\n" +
                              "Select: ");
            
            var key = Console.ReadKey();
            Console.WriteLine();

            switch (key.Key)
            {
                case ConsoleKey.D1:
                    Console.WriteLine("Running TCP Server!");
                    
                    var host = "localhost";
                    var port = 7156;
                    server = new RPCServer(host, port);
                    
                    runSelection = false;
                    break;
                case ConsoleKey.D2:
                    Console.WriteLine("Running UDS Server!");
                    
                    server = new RPCServerUDS();
                    
                    runSelection = false;
                    break;

                default:
                    Console.WriteLine("Input not valid!");
                    break;
            }
        }

        if(server is null)
        {
            Console.WriteLine("Failed to create server instance");
            return;
        }

        server.Start();
        Console.ReadLine();
        await server.StopAsync();
    }
}