# FeatureFlow — Claude Code Instructions

## Project
ASP.NET Core 10 Razor Pages app. Feature request board with CRUD, priority, and status management.

## Stack
- .NET 10 / ASP.NET Core Razor Pages
- EF Core 10 with SQLite
- Bootstrap 5
- xUnit + Moq for testing

## Commands
- Build: `dotnet build`
- Run: `dotnet run --project FeatureFlow.Web`
- Test: `dotnet test`
- EF migrations: `dotnet ef migrations add <Name> --project FeatureFlow.Infrastructure --startup-project FeatureFlow.Web`

## Project Structure
- `FeatureFlow.Web` — Razor Pages, DI setup, wwwroot
- `FeatureFlow.Core` — Models, interfaces, enums
- `FeatureFlow.Infrastructure` — EF Core DbContext, repositories
- `FeatureFlow.Tests` — xUnit test project

## Conventions
- Thin Razor Page models — logic lives in services, not PageModel
- Service interfaces defined in Core, implemented in Infrastructure
- No business logic in DbContext
- Async all the way down
- Use file-scoped namespaces
- Priority enum: Low, Medium, High
- Status enum: Open, InProgress, Done

## Testing
- Test the service layer, not the UI
- Use an in-memory SQLite database for tests, not mocks of DbContext
- Each test class gets its own DbContext instance

## Git
- main branch is protected — all changes via PRs
- Commit messages: conventional commits format (feat:, fix:, test:, chore:)

## Do Not
- Don't put logic in PageModel classes
- Don't use SQL Server (SQLite only for this project)
- Don't create a .http file or minimal API endpoints