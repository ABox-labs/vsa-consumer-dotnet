# AGENTS.md

This repo holds independent sample apps of ABox VSA. Each folder `NN-<name>/` is one sample.

- Treat each sample as a separate repo. Open the sample folder, and run each command in it.
- Do not share a file between two samples. Do not add build files (`Directory.Build.props`, `nuget.config`, `global.json`) to the repo root.
- If a change is necessary in more than one sample, make it in each sample.
- Use only published packages. The versions are in the project files and in `.config/dotnet-tools.json` of each sample. `ABox.Vsa` and `ABox.Vsa.Rules` have the same version. `ABox.Vsa.Blazor` has its own versions. The `umpire` tool has the version of `ABox.Umpire` that `ABox.Vsa.Rules` uses.
- Do not write a package version in a document.
- Read the `AGENTS.md` and the `README.md` of the sample before you change it.
- If you add a sample, add a row to the table in `README.md` and an entry to the matrix in `.github/workflows/ci.yml`.
