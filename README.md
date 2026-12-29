# LeaderboardApp

A Blazor Web App (interactive server rendering) that shows a season leaderboard with search and pagination. The rankings are generated in memory by `MockLeaderboardService`; there is no database.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)

## Run

```
dotnet run --project LeaderboardApp --launch-profile http
```

Then open http://localhost:5193. Use `--launch-profile https` for https://localhost:7109, which needs a trusted development certificate (`dotnet dev-certs https --trust`).

## Test

```
dotnet test --solution LeaderboardApp.slnx
```
