# FeatureFlow

A lightweight feature request board built with ASP.NET Core Razor Pages.

## Features

- Create, edit, and delete feature requests
- Assign **priority** (Low, Medium, High) with colour-coded badges
- Track **status** (Open, In Progress, Done) with inline quick-update buttons
- Sort the request list by priority, status, or creation date
- Automatic database migrations on startup — no manual setup required

## Tech stack

- .NET 10 / ASP.NET Core Razor Pages
- EF Core 10 with SQLite
- Bootstrap 5

## Getting started

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
# Build
dotnet build

# Run — serves on http://localhost:5044 / https://localhost:7194
dotnet run --project FeatureFlow.Web

# Run tests
dotnet test
```

## Project structure

| Project | Role |
|---|---|
| `FeatureFlow.Web` | Razor Pages, DI wiring, static assets |
| `FeatureFlow.Core` | Models, enums, service interfaces |
| `FeatureFlow.Infrastructure` | EF Core DbContext, service implementations, migrations |
| `FeatureFlow.Tests` | xUnit test project |

## Database

The app uses SQLite (`featureflow.db`) and runs pending migrations automatically on startup.

To add a new migration after a model change:

```bash
dotnet ef migrations add <Name> --project FeatureFlow.Infrastructure --startup-project FeatureFlow.Web
```
