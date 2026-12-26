using GameLibraryManager.Domain;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using Xunit;

namespace GameLibraryManager.Tests;

public class CsvExportServiceTests
{
    private static string TempFile(string prefix) =>
        Path.Combine(Path.GetTempPath(), $"{prefix}_{Guid.NewGuid():N}.json");

    [Fact]
    public void ExportGames_CreatesCsvWithHeaderAndRow()
    {
        var gf = TempFile("games"); var pf = TempFile("players"); var sf = TempFile("stats");
        var games = new JsonRepository<Game>(gf);
        var players = new JsonRepository<Player>(pf);
        var stats = new JsonRepository<PlayerStat>(sf);
        games.Add(new Game { Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Rating = 9.5, Developer = "Supergiant" });

        var report = new ReportService(players, games, stats);
        var csv = new CsvExportService(games, players, stats, report);
        var outPath = Path.Combine(Path.GetTempPath(), $"games_export_{Guid.NewGuid():N}.csv");

        csv.ExportGames(outPath);

        var text = File.ReadAllText(outPath);
        Assert.Contains("Id,Title,Genre,ReleaseYear,Rating,Developer", text);
        Assert.Contains("Hades", text);
        Assert.Contains("Supergiant", text);
        File.Delete(outPath);
    }

    [Fact]
    public void ExportAll_CreatesFiveCsvFiles()
    {
        var gf = TempFile("games"); var pf = TempFile("players"); var sf = TempFile("stats");
        var games = new JsonRepository<Game>(gf);
        var players = new JsonRepository<Player>(pf);
        var stats = new JsonRepository<PlayerStat>(sf);
        var p = new Player { Name = "Alice", Email = "a@x.com", Level = 1 };
        var g = new Game { Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Rating = 9.5, Developer = "S" };
        players.Add(p); games.Add(g);
        stats.Add(new PlayerStat { PlayerId = p.Id, GameId = g.Id, HoursPlayed = 2, Score = 100 });

        var report = new ReportService(players, games, stats);
        var csv = new CsvExportService(games, players, stats, report);
        var dir = Path.Combine(Path.GetTempPath(), $"reports_{Guid.NewGuid():N}");

        var files = csv.ExportAll(dir);

        Assert.Equal(5, files.Count);
        Assert.True(File.Exists(Path.Combine(dir, "games.csv")));
        Assert.True(File.Exists(Path.Combine(dir, "players.csv")));
        Assert.True(File.Exists(Path.Combine(dir, "sessions.csv")));
        Assert.True(File.Exists(Path.Combine(dir, "top_players.csv")));
        Assert.True(File.Exists(Path.Combine(dir, "top_scores.csv")));
        Directory.Delete(dir, true);
    }

    [Fact]
    public void ExportGames_EscapesCommasAndQuotes()
    {
        var gf = TempFile("games"); var pf = TempFile("players"); var sf = TempFile("stats");
        var games = new JsonRepository<Game>(gf);
        var players = new JsonRepository<Player>(pf);
        var stats = new JsonRepository<PlayerStat>(sf);
        games.Add(new Game { Title = "Hello, \"World\"", Genre = "G", ReleaseYear = 2020, Rating = 5, Developer = "D" });

        var report = new ReportService(players, games, stats);
        var csv = new CsvExportService(games, players, stats, report);
        var outPath = Path.Combine(Path.GetTempPath(), $"games_export_{Guid.NewGuid():N}.csv");

        csv.ExportGames(outPath);

        var text = File.ReadAllText(outPath);
        Assert.Contains("\"Hello, \"\"World\"\"\"", text);
        File.Delete(outPath);
    }
}
