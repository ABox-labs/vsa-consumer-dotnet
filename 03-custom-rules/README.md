# 03-custom-rules

The app of [`01-minimal`](../01-minimal) with one more architecture rule: a presenter must not use a command. So a presenter sends requests, and only a host sends commands.

| File | Shows |
|---|---|
| `Definition/RuledArchitecture.cs` | The rule |
| `Definition/Ruled.Definition.csproj` | The package `ABox.Vsa.Rules` |
| `.umpireconfig` | The architecture: `RuledArchitecture` |

The class derives from `VsaArchitecture`. The call to `base` keeps the VSA rules. `Presenters` is a concept of VSA, and `ICommand` is a type of `ABox.Messages`:

```csharp
public sealed class RuledArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Presenters>().Denies<ICommand>();
    }
}
```

To add or replace folders, override `DefinePlacement` in the same way.

## Run and check

1. Build: `dotnet build Ruled.slnx`.
2. Run: `dotnet run --project Ruled.csproj`. The app is on http://localhost:5080.
3. Install the tool: `dotnet tool restore`.
4. Check the architecture: `dotnet umpire validate`.

## Break the rule

1. In `IncrementRequest.cs`, derive the record from `Command<IncrementResponse>`, with `using ABox.Messages.Messages;`.
2. Run `dotnet umpire validate`. The exit code is 1, and the finding is:

```text
error UMP001: Presenters type 'CounterPresenter' uses Slice type 'IncrementRequest', and Presenters denies ICommand. Fix: remove the use of 'IncrementRequest' from 'CounterPresenter'.
```

With `VsaArchitecture`, the same code has no finding.
