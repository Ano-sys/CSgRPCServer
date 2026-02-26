# CSgRPCServer – Ausführliche Erklärung

## Vorabinfo
Dieses Projekt ist Teil von [CSgRPCService](https://github.com/Ano-sys/CSgRPCService.git).

## Beschreibung
 Der Server hostet den RPC-Service `SimpleCommunicationService`, nimmt Nachrichten vom [Client](https://github.com/Ano-sys/CSgRPCClient.git) entgegen und schreibt sie in die Konsole.

## Zweck des Servers

Der Server demonstriert, wie ein C#-Dienst:

- einen in Proto definierten Service implementiert,
- über einen Port (`localhost:7156`) lauscht,
- eingehende Requests verarbeitet,
- und kontrolliert wieder herunterfährt.

Im aktuellen Stand ist die Serverlogik absichtlich einfach: Nachricht empfangen und ausgeben.

---

## Relevante Dateien

- `CSgRPCServer/Program.cs`  
  Enthält Service-Implementierung, Serveraufbau, Start und Stop.

- `../Protos/SimpleCommunication.proto`  
  Definiert den Servicevertrag (`SendMessage`).

- `CSgRPCServer/obj/.../SimpleCommunication.cs` und `SimpleCommunicationGrpc.cs`  
  Generierte Typen aus der Proto-Datei.

---

## Codeaufbau im Detail

## 1) Service-Implementierung: `SimpleCommunicationServiceImpl`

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

Aufgabe:

- Erbt vom generierten Service-Base-Typ.
- Überschreibt die RPC-Methode `SendMessage`.
- Schreibt Absenderinfo (`context.Peer`) und Nachricht (`request.Message`) auf die Konsole.
- Liefert ein leeres Erfolgsresultat (`Empty`) zurück.

## 2) `ParseConnection`

```csharp
internal static class ParseConnection
{
    public static string Parse(string host, int port) => $"{host}:{port}";
}
```

Aufgabe:

- Baut nur die Anzeige für Host:Port, z. B. `localhost:7156`.
- Wird für die Statusmeldung beim Serverstart verwendet.

## 3) `RPCServer`

### Konstruktor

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

Aufgabe:

- Registriert den Service (`BindService`).
- Öffnet den angegebenen Port.
- Nutzt unverschlüsselte Credentials (`Insecure`) für lokale Demo-Szenarien.

### Lebenszyklus

```csharp
public void Start() => server.Start();
public Task StopAsync() => server.ShutdownAsync();
```

- `Start`: Beginnt das Lauschen auf dem Port.
- `StopAsync`: Fährt den Server sauber herunter.

## 4) `Program.Main`

Ablauf:

1. Setzt `host = "localhost"`, `port = 7156`.
2. Erstellt und startet `RPCServer`.
3. Schreibt Statusmeldung in die Konsole.
4. Wartet auf Enter.
5. Führt `ShutdownAsync()` aus.

Das ergibt einen kontrollierten, einfachen Server-Lifecycle für Tests.

---

## Laufzeitverhalten

- Solange der Server läuft, können Clients `SendMessage` aufrufen.
- Jede empfangene Nachricht wird sofort in der Serverkonsole angezeigt.
- Nach Enter beendet sich der Server sauber.

---

## Server starten

Vom Workspace-Root aus:

```powershell
dotnet run --project .\csgrpcserver\CSgRPCServer\CSgRPCServer.csproj
```

Danach kann der Client Nachrichten an `localhost:7156` senden.

---

## Typische Erweiterungen im Server

Sinnvolle nächste Schritte:

1. **TLS aktivieren** (statt `Insecure`) für echte Umgebungen.
2. **Validierung** eingehender Daten (z. B. leere/zu große Payloads).
3. **Logging/Tracing** strukturiert erfassen.
4. **Graceful Shutdown bei Signalen** (`Ctrl+C`) robust handhaben.
5. **Weitere RPC-Methoden** (Request/Response, Streaming) ergänzen.

---

## Kurzfazit

Dieser Server ist eine kompakte, verständliche Basis für gRPC in C#: Service implementieren, Port bereitstellen, Requests verarbeiten und sauber beenden. Ideal als Ausgangspunkt für echte Service-Architekturen.