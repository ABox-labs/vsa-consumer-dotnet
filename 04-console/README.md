# 04-console

A VSA console app: 1 feature and 1 plugin, with no views. The app is a library. The AppHost wrapper generates the console project that runs it, and the `umpire` tool checks its architecture.

## Flow of one run

```mermaid
flowchart LR
    C[Command line] --> H[AppHost console]
    H -->|IBus| I[IncrementHandler]
    I -->|derives from| J[JournaledHandler]
    I --> R[CountRepository]
    R --> D[Data/Counts]
```

## Files

| File | Shows |
|---|---|
| `Terminal.csproj` | A library with the AppHost wrapper and the 2 VSA packages |
| `apphost.json` | The host: `Console` |
| `.umpireconfig` | The architecture: `VsaArchitecture` |
| `.config/dotnet-tools.json` | The version of the `umpire` tool |
| `App/Features/Counter/CounterInstaller.cs` | Registers `CountRepository` |
| `App/Features/Counter/Domain/Count.cs` | The entity |
| `App/Features/Counter/Infrastructure/CountRepository.cs` | Keeps each entity in a JSON file |
| `App/Features/Counter/Slices/Increment/` | Command, handler, response |
| `App/Plugins/Journal/JournalInstaller.cs` | Empty: the rules need one installer in a plugin |
| `App/Plugins/Journal/Handlers/JournaledHandler.cs` | A handler base class that features use |

The console host has no log provider, so the console does not show the lines of `JournaledHandler`.

## Run and check

1. Build: `dotnet build Terminal.slnx`.
2. List the operations: `dotnet run`.
3. Run the operation: `dotnet run -- counter increment --name runs --times 2`. Run it again: the value continues.
4. Install the tool: `dotnet tool restore`.
5. Check the architecture: `dotnet umpire validate`. A finding gives exit code 1.

```text
$ dotnet run -- counter increment --name runs --times 2
{
  "value": 2
}
$ dotnet run -- counter increment --name runs --times 2
{
  "value": 4
}
```
