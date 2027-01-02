# 02-tests

The app of [`01-minimal`](../01-minimal) with tests in `Tests/`. The tests compose the full app with no host, then use it through its services.

| File | Shows |
|---|---|
| `Tests/CounterTest.cs` | Composes the app for each test |
| `Tests/IncrementTests.cs` | Two commands give 1, then 2, and each name has its own count |
| `Tests/CounterPresenterTests.cs` | The value of the presenter follows the command |
| `Tests/Tested.Tests.csproj` | NUnit and `ABox.Composition.Microsoft` |
| `global.json` | Microsoft.Testing.Platform for `dotnet test` |

`Detect` finds the installers of the app and of VSA. The tests of one run share the entities in memory, so each test uses its own names:

```csharp
root = new CompositionRoot().Detect(typeof(CounterPresenter).Assembly).Build(new MicrosoftBridge());
scope = root.CreateChild();
```

## Test, run and check

1. Test: `dotnet test --solution Tested.slnx`.
2. Run: `dotnet run --project Tested.csproj`. The app is on http://localhost:5080.
3. Install the tool: `dotnet tool restore`.
4. Check the architecture: `dotnet umpire validate`.
