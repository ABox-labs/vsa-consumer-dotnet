# 03-custom-rules

The app of [`01-minimal`](../01-minimal) with one more architecture rule: the name of a presenter ends with `Presenter`.

| File | Shows |
|---|---|
| `Definition/RuledArchitecture.cs` | The rule |
| `Definition/Ruled.Definition.csproj` | The package `ABox.Vsa.Rules` |
| `.umpireconfig` | The architecture: `RuledArchitecture` |

The class derives from `VsaArchitecture`. The call to `base` keeps the VSA rules. A rule can select a concept of VSA, for example `Slice`, or a type, for example `Presenter`:

```csharp
public sealed class RuledArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Presenter>().NameEndsWith("Presenter");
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

1. Rename the class `CounterPresenter` to `CounterState` in each file of `App/`.
2. Run `dotnet umpire validate`. The exit code is 1, and the finding is:

```text
error UMP002: Presenters type 'CounterState' has a name that does not end with 'Presenter'. Fix: rename 'CounterState' to end with 'Presenter'.
```

With `VsaArchitecture`, the same code has no finding.
