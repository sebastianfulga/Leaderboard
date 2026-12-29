# LeaderboardApp

Blazor Web App on .NET 11 with server interactivity. Shows a leaderboard with search and pagination. Data is generated in memory; there is no database, authentication or external service.

## Layout

- `LeaderboardApp/`: the app. `Components/Pages/Leaderboard.razor` holds nearly all the behaviour, and `Home.razor` embeds that same component.
- `LeaderboardApp/Services/`: `ILeaderboardService` is the data boundary. `MockLeaderboardService` is the only implementation. `Counter` and `Weather` are template demos.
- `LeaderboardApp.Tests/`: xUnit v3 on Microsoft.Testing.Platform. Service tests, bUnit component tests, and HTTP tests that run with production settings.

## Commands

Run from the repository root.

- Build: `dotnet build LeaderboardApp.slnx`
- Test: `dotnet test --solution LeaderboardApp.slnx`
- One test class: `dotnet test --solution LeaderboardApp.slnx --filter-class LeaderboardApp.Tests.HttpTests`
- Run: `dotnet run --project LeaderboardApp --launch-profile http` (http://localhost:5193)
- Vulnerable packages: `dotnet list LeaderboardApp.slnx package --vulnerable --include-transitive`

## Rules that are easy to break

- Warnings are errors, including NuGet vulnerability warnings (`Directory.Build.props`). Fix the cause; do not suppress.
- Package versions go in `Directory.Packages.props`. A `PackageReference` has no `Version`.
- Interactivity is set per page with `@rendermode InteractiveServer`. A page without it renders statically and its `@onclick` handlers do nothing.
- `LoadPageAsync` in `Leaderboard.razor` cancels the previous query and ignores results that arrive late. Keep both when changing it: a service may answer after cancellation.
- The podium is filled once, from the first unfiltered page, and must not change with search or paging.
- No inline event handlers in markup. Put scripts in a collocated `.razor.js` module, as `NavMenu.razor.js` does.
- Bootstrap is vendored in `wwwroot/lib/bootstrap`, so package audits do not cover it. Only `bootstrap.min.css` is used. Replace files from the npm package; do not edit them.
- In bUnit test files, write `Xunit.TestContext`: bUnit has a type with the same name.

## Known and not caused by your change

- Interactive pages log a `SectionRegistry` warning on .NET 11, because `PageTitle` is interactive and `HeadOutlet` is static. Titles still display.
- The header figures in `Leaderboard.razor` (1,000 / 42 / 97.8) are hard-coded, and 97.8 does not match the data (98.4).
- The Sprint, Endurance and Team tabs do nothing yet.
