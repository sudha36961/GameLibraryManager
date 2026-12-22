# UML Class Diagram — Game Library & Player Stats Manager

## Class Diagram

```mermaid
classDiagram
    class ConsoleUI {
        -_games: GameService
        -_players: PlayerService
        +Run() void
        -GamesMenu() void
        -PlayersMenu() void
        -AddGame() void
        -UpdateGame() void
        -DeleteGame() void
        -SearchGames() void
        -SortGames() void
        -AddPlayer() void
        -UpdatePlayer() void
        -DeletePlayer() void
        -SearchPlayers() void
        -SortPlayers() void
    }

    class GameService {
        -_repo: IRepository~Game~
        +Add(dto: GameDto) Game
        +Update(dto: GameDto) Game
        +Delete(id: Guid) void
        +GetAll() IReadOnlyList~Game~
        +Search(query: string, strategy: ISearchStrategy~Game~) IEnumerable~Game~
        +Sort(strategy: ISortStrategy~Game~) IEnumerable~Game~
    }

    class PlayerService {
        -_repo: IRepository~Player~
        +Add(dto: PlayerDto) Player
        +Update(dto: PlayerDto) Player
        +Delete(id: Guid) void
        +GetAll() IReadOnlyList~Player~
        +Search(query: string, strategy: ISearchStrategy~Player~) IEnumerable~Player~
        +Sort(strategy: ISortStrategy~Player~) IEnumerable~Player~
    }

    class IRepository~T~ {
        <<interface>>
        +GetAll() IReadOnlyList~T~
        +GetById(id: Guid) T
        +Add(entity: T) void
        +Update(entity: T) void
        +Delete(id: Guid) void
    }

    class JsonRepository~T~ {
        -_filePath: string
        -_items: List~T~
        -_options: JsonSerializerOptions
        +JsonRepository(filePath: string)
        -LoadFromFile() List~T~
        -SaveToFile() void
    }

    class ISearchStrategy~T~ {
        <<interface>>
        +Search(items: IEnumerable~T~, query: string) IEnumerable~T~
    }

    class ISortStrategy~T~ {
        <<interface>>
        +Sort(items: IEnumerable~T~) IEnumerable~T~
    }

    class GameTitleSearch
    class GameGenreSearch
    class PlayerNameSearch
    class PlayerMinLevelSearch
    class GameTitleAscSort
    class GameRatingDescSort
    class PlayerNameAscSort
    class PlayerLevelDescSort

    class Game {
        +Id: Guid
        +Title: string
        +Genre: string
        +ReleaseYear: int
        +Rating: double
        +Developer: string
    }

    class Player {
        +Id: Guid
        +Name: string
        +Email: string
        +JoinedAt: DateTime
        +Level: int
    }

    class PlayerStat {
        +Id: Guid
        +PlayerId: Guid
        +GameId: Guid
        +HoursPlayed: double
        +Score: int
        +PlayedAt: DateTime
    }

    class GameDto {
        <<record>>
        +Title: string
        +Genre: string
        +ReleaseYear: int
        +Rating: double
        +Developer: string
        +Id: Guid?
    }

    class PlayerDto {
        <<record>>
        +Name: string
        +Email: string
        +Level: int
        +Id: Guid?
    }

    class EntityFactory {
        <<static>>
        +CreateGame(dto: GameDto) Game
        +CreatePlayer(dto: PlayerDto) Player
    }

    class AppLogger {
        <<singleton>>
        +Instance: AppLogger
        +Log(message: string) void
    }

    class AppException {
        <<exception>>
    }
    class ValidationException
    class EntityNotFoundException
    class DuplicateEntityException

    ConsoleUI --> GameService
    ConsoleUI --> PlayerService
    GameService --> IRepository~Game~
    PlayerService --> IRepository~Player~
    GameService --> ISearchStrategy~Game~
    GameService --> ISortStrategy~Game~
    PlayerService --> ISearchStrategy~Player~
    PlayerService --> ISortStrategy~Player~
    GameService --> EntityFactory
    PlayerService --> EntityFactory
    GameService --> AppLogger
    PlayerService --> AppLogger

    IRepository~T~ <|.. JsonRepository~T~
    ISearchStrategy~T~ <|.. GameTitleSearch
    ISearchStrategy~T~ <|.. GameGenreSearch
    ISearchStrategy~T~ <|.. PlayerNameSearch
    ISearchStrategy~T~ <|.. PlayerMinLevelSearch
    ISortStrategy~T~ <|.. GameTitleAscSort
    ISortStrategy~T~ <|.. GameRatingDescSort
    ISortStrategy~T~ <|.. PlayerNameAscSort
    ISortStrategy~T~ <|.. PlayerLevelDescSort

    JsonRepository~T~ ..> Game : stores
    JsonRepository~T~ ..> Player : stores
    PlayerStat --> Player
    PlayerStat --> Game

    AppException <|-- ValidationException
    AppException <|-- EntityNotFoundException
    AppException <|-- DuplicateEntityException
```

## Design Patterns Used

| Pattern | Classes | Purpose |
|---------|---------|---------|
| Repository | `IRepository<T>`, `JsonRepository<T>` | Decouple persistence from business logic |
| Strategy | `ISearchStrategy<T>`, `ISortStrategy<T>` + 8 implementations | Interchangeable search/sort algorithms |
| Factory | `EntityFactory` | Centralized creation + validation |
| Singleton | `AppLogger` | Single logging instance |
| Dependency Injection | Services take `IRepository<T>` via constructor | Testable, loosely coupled |