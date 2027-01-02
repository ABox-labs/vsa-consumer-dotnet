# AGENTS.md

Tested is a VSA app on the ABox packages. For the structure of an app and its rules, read the [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md).

- The app is a library. Do not add a `Program.cs`: the AppHost wrapper writes it from `apphost.json`.
- Each namespace starts with `Tested` and follows the folders, for example `Tested.App.Features.Counter`.
- `IRepository` keeps entities in memory by default. If a feature needs other services, register them in its `Installer`. A plugin always has one installer. The app detects installers, handlers and presenters.
- Put the Blazor components in `App/Views/`. A component uses presenters only. For the views, read the [views guide](https://github.com/ABox-labs/vsa-blazor/blob/main/docs/views.md).
- A presenter sends a `Command` through `IBus`. A handler sends a `Request` or an `IntegrationEvent`.
- A slice has one handler. The response of a command implements `IResponse`.
- Put the tests in `Tests/`. A test class derives from `CounterTest`, which composes the app.
- Write no comments in C# code. Put the information in a name.
- After a change, run `dotnet test --solution Tested.slnx` and `dotnet umpire validate`.
