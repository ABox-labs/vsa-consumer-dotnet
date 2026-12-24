# 04-console

A VSA console app on the [ABox](https://github.com/ABox-labs/vsa) packages: 1 feature and 1 plugin, with no views. The app is a library. The AppHost wrapper runs it, and the `umpire` tool checks it. All packages come from nuget.org, so no token is necessary.

## Flow of one run

```mermaid
flowchart LR
    C[Command line] --> H[AppHost console]
    H -->|IBus| I[IncrementHandler]
    I -->|derives from| J[JournaledHandler]
    I --> S[CountStore]
    I --> W[CountWriter]
```

## Files

| File | Shows |
|---|---|
| `Terminal.csproj` | A library with the AppHost wrapper and the 2 VSA packages |
| `apphost.json` | The host, the setup method and the root of the operation names |
| `.umpireconfig` | The architecture: `VsaArchitecture` |
| `.config/dotnet-tools.json` | The version of the `umpire` tool |
| `App/TerminalSetup.cs` | `VsaKernel` installs the modules |
| `App/Features/Counter/CounterModule.cs` | Registers `CountStore` and `CountWriter` |
| `App/Features/Counter/Infrastructure/` | The value in memory, and the output |
| `App/Features/Counter/Slices/Increment/` | Command, handler, response |
| `App/Plugins/Journal/Handlers/JournaledHandler.cs` | A handler base class that features use |

The console host has no log provider, so the console does not show the lines of `JournaledHandler`.

## Run and check

1. Build: `dotnet build Terminal.slnx`.
2. List the operations: `dotnet run`.
3. Run the operation: `dotnet run -- counter increment --times 2`.
4. Install the tool: `dotnet tool restore`.
5. Check the architecture: `dotnet umpire validate`. A finding gives exit code 1.

```text
$ dotnet run -- counter increment --times 2
Count: 1
Count: 2
{
  "value": 2
}
```
