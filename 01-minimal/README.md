# 01-minimal

A small VSA web app: 1 feature, 1 plugin and 1 page. The app is a library. The AppHost wrapper generates the web project that runs it, and the `umpire` tool checks its architecture.

## Flow of one click

```mermaid
flowchart LR
    V[CounterPanel] --> P[CounterPresenter]
    P -->|IBus| H[IncrementHandler]
    H -->|derives from| J[JournaledHandler]
    H --> S[CountStore]
```

## Files

| File | Shows |
|---|---|
| `Minimal.csproj` | A Razor library with the AppHost wrapper and the VSA packages |
| `apphost.json` | The host: `Web` |
| `.umpireconfig` | The architecture: `VsaArchitecture` |
| `.config/dotnet-tools.json` | The version of the `umpire` tool |
| `App/Features/Counter/CounterInstaller.cs` | Registers `CountStore` |
| `App/Features/Counter/Infrastructure/CountStore.cs` | The value in memory |
| `App/Features/Counter/Slices/Increment/` | Request, handler, response |
| `App/Features/Counter/Presenters/CounterPresenter.cs` | Sends the request, keeps the value |
| `App/Plugins/Journal/JournalInstaller.cs` | Empty: the rules need one installer in a plugin |
| `App/Plugins/Journal/Handlers/JournaledHandler.cs` | A handler base class that features use |
| `App/Views/Root.razor` | The page root: it inherits `ViewsRoot` |
| `App/Views/Pages/CounterPage.razor` | Injects the presenter |
| `App/Views/Pages/CounterPanel.razor` | Shows the value and the button |

## Run and check

1. Run: `dotnet run`.
2. Open http://localhost:5080 and click **Add 1**. The log shows `Journal: IncrementRequest gave IncrementResponse { Value = 1 }`.
3. Install the tool: `dotnet tool restore`.
4. Check the architecture: `dotnet umpire validate`. A finding gives exit code 1.
