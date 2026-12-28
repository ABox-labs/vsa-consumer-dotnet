# AGENTS.md

Ruled is a VSA app on the ABox packages. For the structure of an app and its rules, read the [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md).

- The app is a library. Do not add a `Program.cs`: the AppHost wrapper writes it from `apphost.json`.
- Each namespace starts with `Ruled` and follows the folders, for example `Ruled.App.Features.Counter`.
- `IRepository` keeps entities in memory by default. If a feature needs other services, register them in its `Installer`. A plugin always has one installer. The app detects installers, handlers and presenters.
- Put the Blazor components in `App/Views/`. A component uses presenters only.
- Code in the app sends a `Request` or a `Command` through `IBus`. A presenter does not call a handler or a repository.
- Put the rules in `Definition/RuledArchitecture.cs`. The app does not reference `Definition/`.
- Write no comments in C# code. Put the information in a name.
- After a change, run `dotnet build Ruled.slnx` and `dotnet umpire validate`.
