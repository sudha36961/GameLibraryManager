# Game Library & Player Stats Manager

Console-based C# management system for an indie game studio.

## Prerequisites
- .NET 10 SDK

## Build
```bash
dotnet build
```

## Run
```bash
dotnet run --project src/GameLibraryManager
```

## Test
```bash
dotnet test
```

## Features
- Add / update / delete / list games and players
- Search (Strategy pattern) by title, genre, name, minimum level
- Sort (Strategy pattern) by title, rating, name, level
- JSON persistence under `src/GameLibraryManager/bin/Debug/net10.0/data/`
- Validation + custom exception hierarchy
- 12 unit tests (xUnit)

## Design Patterns
Repository, Strategy, Factory, Singleton, Dependency Injection

## UML
See `UML_DIAGRAM.md`