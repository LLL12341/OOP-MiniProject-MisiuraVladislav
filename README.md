# Coworking Desk Booking System

Console mini-project for booking coworking desks. The application supports desk selection, standard or student pricing, booking cancellation, active booking review, revenue analytics, desk popularity analytics, and JSON persistence.

## Release Status

Version prepared for release: `v1.0.0`

The project is organized as a Clean Architecture style solution:

- `src/MyProject.Domain` - entities, enums, repository abstractions, pricing strategies, shared result type.
- `src/MyProject.Application` - booking use cases and LINQ analytics.
- `src/MyProject.Infrastructure` - file and in-memory repositories.
- `src/MyProject.Console` - command-line interface.
- `tests/MyProject.Tests` - xUnit tests for service behavior and workflows.
- `docs` - release, demo, architecture, and course coverage materials.

## Requirements

- .NET SDK 9.0

## Run

```powershell
dotnet run --project src/MyProject.Console/MyProject.Console.csproj
```

The app stores data in `database.json` at the repository root when that file exists, otherwise in the current working directory.

## Test

```powershell
dotnet test
```

For coverage:

```powershell
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=json
```

## Main Documentation

- [User guide](USER_GUIDE.md)
- [Developer guide](DEVELOPER_GUIDE.md)
- [Testing guide](TESTING.md)
- [Demo script](DEMO.md)
- [Final report](FINAL_REPORT.md)
- [Changelog](CHANGELOG.md)
- [Release plan](docs/release-plan.md)
- [Defense Q&A](docs/defense-qa.md)
- [Syllabus coverage](docs/syllabus-coverage.md)
- [Architecture UML](docs/architecture.puml)
- [Use-case UML](docs/use-cases.puml)

