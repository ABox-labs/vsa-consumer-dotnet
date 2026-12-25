# 03-custom-rules

The app of [`01-minimal`](../01-minimal) with one more architecture rule: a presenter must not use the infrastructure or the domain. So a presenter gets its data only through messages.

| File | Shows |
|---|---|
| `Definition/RuledArchitecture.cs` | The rule |
| `Definition/Ruled.Definition.csproj` | The package `ABox.Vsa.Rules` |
| `.umpireconfig` | The architecture: `RuledArchitecture` |

The class derives from `VsaArchitecture`. The call to `base` keeps the VSA rules:

```csharp
public sealed class RuledArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Presenters>().Denies<Infrastructure>().And<Domain>();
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

1. Give `CounterPresenter` a constructor parameter `CountStore store`, and use it.
2. Run `dotnet umpire validate`. The exit code is 1, and the finding is:

```text
error UMP001: Presenters type 'CounterPresenter' uses Infrastructure type 'CountStore', and Presenters denies (Infrastructure | Domain). Fix: remove the use of 'CountStore' from 'CounterPresenter'.
```

With `VsaArchitecture`, the same code has no finding.
