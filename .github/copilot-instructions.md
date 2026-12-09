# Task-tracker factory

This repository is a low-autonomy Bright Factory Framework demo.
People choose issues, steer work, and approve changes. Do not auto-merge,
auto-release, or assign work to a cloud agent without a person's request.

## Stack and commands

- ASP.NET Core on .NET 10 LTS; plain HTML, CSS, and JavaScript.
- `src/TaskTracker/`: API, in-memory store, and browser UI.
- `tests/TaskTracker.Tests/`: xUnit HTTP integration tests.
- Restore: `dotnet restore --locked-mode`.
- Format: `dotnet format --verify-no-changes --no-restore`.
- Build: `dotnet build --configuration Release --no-restore`.
- Test: `dotnet test --configuration Release --no-build`.
- Run: `dotnet run --project src/TaskTracker --no-launch-profile --urls http://localhost:5217`.
- On this Windows setup, the SDK is installed in `.dotnet`; invoke
  `.\.dotnet\dotnet.exe` instead of `dotnet`, or add that directory to the
  current shell's PATH. Use backslashes in Windows filesystem paths.
- If a managed device blocks NuGet, restore with
  `--source https://packagefeedproxy.microsoft.io/nuget/v3/index.json`.

## First work type: test-backed bug fixes

1. Use the issue's human-written acceptance criteria. Ask about ambiguity;
   never invent requirements to make the issue eligible.
2. Add a focused regression test and demonstrate its failure before fixing.
3. Make the smallest fix, then run the checks above.
4. Report the failing-then-passing evidence and link the issue in the PR.
5. Stop for a person when the fix needs authentication, persistence,
   infrastructure, dependency changes, or edits to factory controls.

Do not delete, skip, weaken, or change existing assertions to get green.
Factory controls include `.github/`, `global.json`, and
`Directory.Build.props`; changing them is separate maintainer work.
Do not silently swallow errors. Show actionable errors in the browser,
return appropriate HTTP status codes, and use ASP.NET Core logging.
Tasks are synthetic, shared, and in memory; do not claim durable storage
or production readiness. Never add real personal data or secrets.
