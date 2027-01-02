# vsa-consumer-dotnet

Basic reference apps for [ABox VSA](https://github.com/ABox-labs/vsa). Each sample is a separate .NET app that uses only the published packages of nuget.org, so no token is necessary. CI builds, checks and runs each sample.

## Samples

| Folder | App | Shows |
|---|---|---|
| [`01-minimal`](01-minimal) | `Minimal` | A web app: 1 feature, 1 plugin, 1 page |
| [`02-tests`](02-tests) | `Tested` | The app of 01 with tests |
| [`03-custom-rules`](03-custom-rules) | `Ruled` | The app of 01 with its own rule |
| [`04-console`](04-console) | `Terminal` | The feature of 01 on the console |

Each sample has the same `Counter` feature. A diff between two samples shows only the topic of the sample.

## Use a sample

You need the .NET 10 SDK.

1. Go to the sample folder, for example `cd 01-minimal`.
2. Build and run the app: `dotnet run`.
3. Install the `umpire` tool: `dotnet tool restore`.
4. Check the architecture: `dotnet umpire validate`. A finding gives exit code 1.

To start your own app from a sample, copy its folder. For the structure of an app and its rules, read the [app guide](https://github.com/ABox-labs/vsa/blob/main/docs/app.md).
