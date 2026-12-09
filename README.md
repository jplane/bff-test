# Bright Factory task-tracker demo

A small ASP.NET Core application used to exercise the
[Bright Factory Framework](https://aiappsgbb.github.io/bff/):
human-written issue -> agent implementation -> automated evidence ->
human-reviewed pull request.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
From the repository root:

```powershell
dotnet restore --locked-mode
dotnet run --project .\src\TaskTracker --no-launch-profile --urls http://localhost:5217
```

Open <http://localhost:5217>. On the original Windows setup, use
`.\.dotnet\dotnet.exe` in place of `dotnet` for the repository-local SDK.
On managed devices that block NuGet, add
`--source https://packagefeedproxy.microsoft.io/nuget/v3/index.json`
to the restore command.

Create, complete, reopen, and delete tasks. Tasks are shared by all
visitors and stored **in memory only**: restarting clears them. There is
no sign-in. Use synthetic data, not personal or sensitive information.
This is a demo application, not a production task service.

## Check a change

```powershell
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

CI runs those same gates and publishes test results. CodeQL scans C# on
pushes, pull requests, and a weekly schedule. Dependabot proposes package
and Actions updates; people review those separately from bug fixes.

## Operate the first factory line

**Work type:** test-backed bug fixes in this app. **Autonomy:** low.
The maintainer is `@jplane`; a distinct human reviewer must approve
changes. Authentication, durable storage, infrastructure, dependency
changes, and changes to factory controls are outside this work type.

1. Open a **Test-backed bug fix** issue with reproduction steps and
   acceptance criteria.
2. Start a branch and ask Copilot to use the `test-backed-bugfix` skill.
   The shared instructions are in `.github/copilot-instructions.md`.
3. Add a regression test, see it fail, then make the smallest fix.
4. Open a PR using the evidence checklist. CI and CodeQL supply the
   automated evidence; neither replaces human review.
5. A person other than the author reviews the final diff and approves
   merge. Revert the PR if the behavior needs to be rolled back.

The initial repository bootstrap is the only direct `main` publication,
before branch rules exist. Once configured, the `main` ruleset should
require a PR, a human approval, resolved conversations, fresh approval
after changes, and successful CI and CodeQL checks, with no bypass.
`CODEOWNERS` routes review; it is not an edit-permission boundary.
Copilot review is additional feedback and must not count as a human
approval. Its availability depends on the account's plan and settings.

If running this solo, add a distinct collaborator before completing
the reviewed-merge demonstration. A second account belonging to the
same person is not an independent reviewer.

Record issue-to-merge time, review rounds, regressions, and agent usage
for this work type. Start with the first PR rather than inventing a
baseline. Repeated corrections become regression cases and instruction
improvements, reviewed by a maintainer.

To dim back up, stop agent work, retain the same gates, and complete the
branch manually. Cloud agents, automatic assignment, automatic merges,
and deployment are not enabled by this starter.
