# Development Log — Game Library & Player Stats Manager

## 2025-12-22 (Day 1) — 3h
- Set up .NET solution and two projects (console app + xUnit test project)
- Created folder structure (Domain, DTOs, Services, Repositories, Strategies, Factories, Utilities, UI)
- Implemented domain models: Game, Player, PlayerStat
- Implemented DTOs: GameDto, PlayerDto
- Implemented custom exception hierarchy
- Implemented generic JSON repository (JsonRepository<T>)
- Implemented Strategy pattern for search and sort (8 strategy classes)
- Implemented EntityFactory with validation
- Implemented GameService and PlayerService
- Implemented AppLogger singleton
- Implemented ConsoleUI with full menu system
- Wired dependencies in Program.cs
- Build succeeded on .NET 10

## 2025-12-22 (Day 1 cont.) — 1.5h
- Wrote 12 unit tests (xUnit)
- All 12 tests pass
- Added UML class diagram (UML_DIAGRAM.md)
- Verified app end-to-end: add game -> search -> sort -> add player -> exit -> restart -> data persisted

## 2025-12-23 (Day 2) — 1.5h
- Added PlayerStatService for recording play sessions (hours played, score)
- Added validation: hours must be positive, score cannot be negative, player/game must exist
- Wrote 3 unit tests for PlayerStatService
- All 15 tests pass

## 2025-12-23 (Day 3 cont.) — 0.5h
- Removed # prefix from ID display in Game, Player, PlayerStat ToString()
- Cleaned repo: removed .DS_Store and duplicate solution files from git
- Verified build and 19/19 tests passing

## 2025-12-23 (Day 2) — 3.5h
- Created src/GameLibraryManager/Algorithms/ManualAlgorithms.cs with:
  * Bubble Sort for Games by Title (O(n²))
  * Bubble Sort for Games by Rating desc
  * Bubble Sort for Players by Name
  * Linear Search for Games by Title (case-insensitive)
  * Linear Search for Player by Id
  * Linear Search for Game by Id
- Created ManualStrategies.cs with 4 strategy adapters (GameTitleBubbleSortStrategy,
  PlayerNameBubbleSortStrategy, GameTitleLinearSearchStrategy, PlayerIdLinearSearchStrategy)
- Updated ConsoleUI search/sort menus to offer Manual vs LINQ comparison
- Added 4 unit tests comparing manual bubble sort output to LINQ OrderBy
- Total 23 tests passing
- Verified in app: manual bubble sort matches LINQ, manual linear search finds games by title

## 2025-12-23 (Day 2 cont.) — 0.5h
- Wired manual sort/search strategies into ConsoleUI menus (LINQ vs manual options)
- Restored root GameLibraryManager.sln after cleanup
- Build succeeded, 23 tests passing

## 2025-12-24 (Day 3) — 3.5h
- Added ReportService: TopPlayersByHours, TopScores, TopGamesByRating
- Added Reports menu (option 4) to ConsoleUI
- Added 3 unit tests for ReportService -> 26 tests passing
- Verified reports end-to-end with multiple players, sessions, scores

## 2025-12-26 (Day 4) — 3.5h
- Added CsvExportService (games, players, sessions, top players, top scores)
- Wired CsvExportService into Program.cs and ConsoleUI
- Added Reports & Export menu option 4 to export all CSVs
- Added 3 unit tests for CsvExportService -> 29 tests passing
- Verified reports/*.csv generated at runtime
