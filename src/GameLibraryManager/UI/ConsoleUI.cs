using GameLibraryManager.Domain;
using GameLibraryManager.DTOs;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Services;
using GameLibraryManager.Strategies;

namespace GameLibraryManager.UI;

public class ConsoleUI
{
    private readonly GameService _games;
    private readonly PlayerService _players;
    private readonly PlayerStatService _stats;
    private readonly ReportService _reports;
    private readonly CsvExportService _csv;

    public ConsoleUI(GameService games, PlayerService players, PlayerStatService stats,
                     ReportService reports, CsvExportService csv)
    {
        _games = games; _players = players; _stats = stats; _reports = reports; _csv = csv;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== GAME LIBRARY & PLAYER STATS MANAGER ===");
            Console.WriteLine("1. Games menu");
            Console.WriteLine("2. Players menu");
            Console.WriteLine("3. Play sessions menu");
            Console.WriteLine("4. Reports & Export menu");
            Console.WriteLine("0. Exit");
            Console.Write("Select: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": GamesMenu(); break;
                    case "2": PlayersMenu(); break;
                    case "3": PlaySessionsMenu(); break;
                    case "4": ReportsMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); Pause(); break;
                }
            }
            catch (AppException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); Pause(); }
            catch (Exception ex) { Console.WriteLine($"[UNEXPECTED] {ex.Message}"); Pause(); }
        }
    }

    private void GamesMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- GAMES ---");
            Console.WriteLine("1. List games");
            Console.WriteLine("2. Add game");
            Console.WriteLine("3. Update game");
            Console.WriteLine("4. Delete game");
            Console.WriteLine("5. Search games");
            Console.WriteLine("6. Sort games");
            Console.WriteLine("0. Back");
            Console.Write("Select: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": ListGames(); break;
                    case "2": AddGame(); break;
                    case "3": UpdateGame(); break;
                    case "4": DeleteGame(); break;
                    case "5": SearchGames(); break;
                    case "6": SortGames(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            catch (AppException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            Pause();
        }
    }

    private void ListGames()
    {
        var games = _games.GetAll();
        if (games.Count == 0) { Console.WriteLine("No games."); return; }
        foreach (var g in games) Console.WriteLine(g);
    }

    private void AddGame()
    {
        Console.Write("Title: "); var title = Console.ReadLine() ?? "";
        Console.Write("Genre: "); var genre = Console.ReadLine() ?? "";
        Console.Write("Release year: ");
        if (!int.TryParse(Console.ReadLine(), out var year)) throw new ValidationException("Year must be numeric.");
        Console.Write("Rating (0-10): ");
        if (!double.TryParse(Console.ReadLine(), out var rating)) throw new ValidationException("Rating must be numeric.");
        Console.Write("Developer: "); var dev = Console.ReadLine() ?? "";

        var game = _games.Add(new GameDto(title, genre, year, rating, dev));
        Console.WriteLine($"Added: {game}");
    }

    private void UpdateGame()
    {
        Console.Write("Game id: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) throw new ValidationException("Invalid id.");
        var existing = _games.GetAll().FirstOrDefault(g => g.Id == id)
                       ?? throw new EntityNotFoundException("Game", id);

        Console.Write($"Title [{existing.Title}]: "); var title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title)) title = existing.Title;
        Console.Write($"Genre [{existing.Genre}]: "); var genre = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(genre)) genre = existing.Genre;
        Console.Write($"Release year [{existing.ReleaseYear}]: "); var yearStr = Console.ReadLine();
        var year = string.IsNullOrWhiteSpace(yearStr) ? existing.ReleaseYear : int.Parse(yearStr);
        Console.Write($"Rating [{existing.Rating}]: "); var ratingStr = Console.ReadLine();
        var rating = string.IsNullOrWhiteSpace(ratingStr) ? existing.Rating : double.Parse(ratingStr);
        Console.Write($"Developer [{existing.Developer}]: "); var dev = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(dev)) dev = existing.Developer;

        var updated = _games.Update(new GameDto(title!, genre!, year, rating, dev!, id));
        Console.WriteLine($"Updated: {updated}");
    }

    private void DeleteGame()
    {
        Console.Write("Game id: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) throw new ValidationException("Invalid id.");
        _games.Delete(id);
        Console.WriteLine("Deleted.");
    }

    private void SearchGames()
    {
        Console.WriteLine("1. Search by title (LINQ)");
        Console.WriteLine("2. Search by genre (LINQ)");
        Console.WriteLine("3. Search by title (manual linear search)");
        Console.Write("Choice: "); var c = Console.ReadLine();
        Console.Write("Query: "); var query = Console.ReadLine() ?? "";

        ISearchStrategy<Game> strategy = c switch
        {
            "1" => new GameTitleSearch(),
            "2" => new GameGenreSearch(),
            "3" => new GameTitleLinearSearchStrategy(),
            _ => throw new ValidationException("Invalid search option.")
        };
        var results = _games.Search(query, strategy).ToList();
        if (results.Count == 0) { Console.WriteLine("No matches."); return; }
        foreach (var g in results) Console.WriteLine(g);
    }

    private void SortGames()
    {
        Console.WriteLine("1. Title A->Z (LINQ built-in)");
        Console.WriteLine("2. Rating high->low (LINQ built-in)");
        Console.WriteLine("3. Title A->Z (manual bubble sort)");
        Console.WriteLine("4. Rating high->low (manual bubble sort)");
        Console.Write("Choice: "); var c = Console.ReadLine();
        ISortStrategy<Game> strategy = c switch
        {
            "1" => new GameTitleAscSort(),
            "2" => new GameRatingDescSort(),
            "3" => new GameTitleBubbleSortStrategy(),
            "4" => new ManualRatingBubbleSortAdapter(),
            _ => throw new ValidationException("Invalid sort option.")
        };
        var results = _games.Sort(strategy).ToList();
        foreach (var g in results) Console.WriteLine(g);
        Console.WriteLine($"Sorted {results.Count} games using {(c == "1" || c == "2" ? "LINQ" : "manual bubble sort")}.");
    }

    private void PlayersMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- PLAYERS ---");
            Console.WriteLine("1. List players");
            Console.WriteLine("2. Add player");
            Console.WriteLine("3. Update player");
            Console.WriteLine("4. Delete player");
            Console.WriteLine("5. Search players");
            Console.WriteLine("6. Sort players");
            Console.WriteLine("0. Back");
            Console.Write("Select: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": ListPlayers(); break;
                    case "2": AddPlayer(); break;
                    case "3": UpdatePlayer(); break;
                    case "4": DeletePlayer(); break;
                    case "5": SearchPlayers(); break;
                    case "6": SortPlayers(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            catch (AppException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            Pause();
        }
    }

    private void ListPlayers()
    {
        var players = _players.GetAll();
        if (players.Count == 0) { Console.WriteLine("No players."); return; }
        foreach (var p in players) Console.WriteLine(p);
    }

    private void AddPlayer()
    {
        Console.Write("Name: "); var name = Console.ReadLine() ?? "";
        Console.Write("Email: "); var email = Console.ReadLine() ?? "";
        Console.Write("Level: ");
        if (!int.TryParse(Console.ReadLine(), out var level)) throw new ValidationException("Level must be numeric.");
        var player = _players.Add(new PlayerDto(name, email, level));
        Console.WriteLine($"Added: {player}");
    }

    private void UpdatePlayer()
    {
        Console.Write("Player id: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) throw new ValidationException("Invalid id.");
        var existing = _players.GetAll().FirstOrDefault(p => p.Id == id)
                       ?? throw new EntityNotFoundException("Player", id);

        Console.Write($"Name [{existing.Name}]: "); var name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) name = existing.Name;
        Console.Write($"Email [{existing.Email}]: "); var email = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(email)) email = existing.Email;
        Console.Write($"Level [{existing.Level}]: "); var levelStr = Console.ReadLine();
        var level = string.IsNullOrWhiteSpace(levelStr) ? existing.Level : int.Parse(levelStr);

        var updated = _players.Update(new PlayerDto(name!, email!, level, id));
        Console.WriteLine($"Updated: {updated}");
    }

    private void DeletePlayer()
    {
        Console.Write("Player id: ");
        if (!int.TryParse(Console.ReadLine(), out var id)) throw new ValidationException("Invalid id.");
        _players.Delete(id);
        Console.WriteLine("Deleted.");
    }

    private void SearchPlayers()
    {
        Console.WriteLine("1. Search by name (LINQ)");
        Console.WriteLine("2. Search by minimum level (LINQ)");
        Console.WriteLine("3. Search by ID (manual linear search)");
        Console.Write("Choice: "); var c = Console.ReadLine();
        Console.Write("Query: "); var query = Console.ReadLine() ?? "";
        ISearchStrategy<Player> strategy = c switch
        {
            "1" => new PlayerNameSearch(),
            "2" => new PlayerMinLevelSearch(),
            "3" => new PlayerIdLinearSearchStrategy(),
            _ => throw new ValidationException("Invalid search option.")
        };
        var results = _players.Search(query, strategy).ToList();
        if (results.Count == 0) { Console.WriteLine("No matches."); return; }
        foreach (var p in results) Console.WriteLine(p);
    }

    private void SortPlayers()
    {
        Console.WriteLine("1. Name A->Z (LINQ built-in)");
        Console.WriteLine("2. Level high->low (LINQ built-in)");
        Console.WriteLine("3. Name A->Z (manual bubble sort)");
        Console.Write("Choice: "); var c = Console.ReadLine();
        ISortStrategy<Player> strategy = c switch
        {
            "1" => new PlayerNameAscSort(),
            "2" => new PlayerLevelDescSort(),
            "3" => new PlayerNameBubbleSortStrategy(),
            _ => throw new ValidationException("Invalid sort option.")
        };
        foreach (var p in _players.Sort(strategy)) Console.WriteLine(p);
    }

    private void PlaySessionsMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- PLAY SESSIONS ---");
            Console.WriteLine("1. Record a play session");
            Console.WriteLine("2. List all sessions");
            Console.WriteLine("3. Sessions for a player");
            Console.WriteLine("0. Back");
            Console.Write("Select: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": RecordSession(); break;
                    case "2": ListSessions(); break;
                    case "3": SessionsByPlayer(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            catch (AppException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            Pause();
        }
    }

    private void RecordSession()
    {
        Console.Write("Player id: ");
        if (!int.TryParse(Console.ReadLine(), out var playerId)) throw new ValidationException("Invalid id.");
        Console.Write("Game id: ");
        if (!int.TryParse(Console.ReadLine(), out var gameId)) throw new ValidationException("Invalid id.");
        Console.Write("Hours played: ");
        if (!double.TryParse(Console.ReadLine(), out var hours)) throw new ValidationException("Hours must be numeric.");
        Console.Write("Score: ");
        if (!int.TryParse(Console.ReadLine(), out var score)) throw new ValidationException("Score must be an integer.");
        var stat = _stats.Record(playerId, gameId, hours, score);
        Console.WriteLine($"Recorded: {stat}");
    }

    private void ListSessions()
    {
        var all = _stats.GetAll();
        if (all.Count == 0) { Console.WriteLine("No sessions."); return; }
        foreach (var s in all) Console.WriteLine(s);
    }

    private void SessionsByPlayer()
    {
        Console.Write("Player id: ");
        if (!int.TryParse(Console.ReadLine(), out var playerId)) throw new ValidationException("Invalid id.");
        var list = _stats.GetByPlayer(playerId).ToList();
        if (list.Count == 0) { Console.WriteLine("No sessions for that player."); return; }
        foreach (var s in list) Console.WriteLine(s);
    }

    private void ReportsMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- REPORTS & EXPORT ---");
            Console.WriteLine("1. Top players by hours");
            Console.WriteLine("2. Top scores");
            Console.WriteLine("3. Top games by rating");
            Console.WriteLine("4. Export all reports to CSV");
            Console.WriteLine("0. Back");
            Console.Write("Select: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        foreach (var r in _reports.TopPlayersByHours())
                            Console.WriteLine($"{r.PlayerId} {r.PlayerName} - {r.TotalHours:F1}h ({r.Sessions} sessions)");
                        break;
                    case "2":
                        foreach (var r in _reports.TopScores())
                            Console.WriteLine($"{r.PlayerName} scored {r.Score} on {r.GameTitle} at {r.PlayedAt:yyyy-MM-dd}");
                        break;
                    case "3":
                        foreach (var g in _reports.TopGamesByRating())
                            Console.WriteLine(g);
                        break;
                    case "4":
                        var outDir = Path.Combine(AppContext.BaseDirectory, "reports");
                        var files = _csv.ExportAll(outDir);
                        Console.WriteLine($"Exported {files.Count} CSV files to:\n{outDir}");
                        foreach (var f in files) Console.WriteLine($"  - {Path.GetFileName(f)}");
                        break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
            catch (AppException ex) { Console.WriteLine($"[ERROR] {ex.Message}"); }
            Pause();
        }
    }

    private static void Pause()
    {
        Console.WriteLine("Press any key...");
        Console.ReadKey(true);
    }
}
