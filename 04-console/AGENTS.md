# AGENTS.md

Terminal is a VSA app on the ABox packages. For the structure of an app and its rules, read the [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md).

- The app is a library. Do not add a `Program.cs`: the AppHost wrapper writes it from `apphost.json`.
- Each namespace starts with `Terminal` and follows the folders, for example `Terminal.App.Features.Counter`.
- A feature registers its services in its `Installer`. A plugin always has one installer. The app detects installers, handlers and presenters.
- A `Command` that has a handler is an operation of the console. Its `Key` is the name of the operation.
- The response of a command implements `IResponse`. It is the output of the console.
- `JsonFileRepository` keeps its files in `Data/`, in the working folder.
- Write no comments in C# code. Put the information in a name.
- After a change, run `dotnet build` and `dotnet umpire validate`.
