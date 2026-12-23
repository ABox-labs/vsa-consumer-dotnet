# AGENTS.md

Terminal is a VSA app on the packages `ABox.Vsa` and `ABox.Vsa.Rules`. For the structure of an app and its rules, read the [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md).

- The app is a library. Do not add a `Program.cs`: the AppHost wrapper writes it from `apphost.json`.
- Each namespace starts with `Terminal` and follows the folders below `App/`.
- An `ICommand` that has a handler is an operation of the console.
- Put the output to the console in a class in `Infrastructure/`.
- Write no comments in C# code. Put the information in a name.
- After a change, run `dotnet build Terminal.slnx` and `dotnet umpire validate`.
