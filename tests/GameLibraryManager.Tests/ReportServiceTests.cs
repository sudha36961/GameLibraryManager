using GameLibraryManager.Domain;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using Xunit;

namespace GameLibraryManager.Tests;

public class ReportServiceTests
{
    private static string TempFile(string prefix) =>
        Path.Combine(Path.GetTempPath(), $"{prefix}_{Guid.NewGuid():N}.json");

    [Fact]
    public void TopPlayersByHours_ReturnsMostActiveFirst()
    {
        var pf = TempFile("players"); var gf = TempFile("games"); var sf = TempFile("stats");
        var players = new JsonRepository<Player>(pf);
        var games = new JsonRepository<Game>(gf);
        var stats = new JsonRepository<PlayerStat>(sf);
        var p1 = new Player { Name = "Alice", Email = "a@x.com", Level = 1 };
        var p2 = new Player { Name = "Bob", Email = "b@x.com", Level = 1 };
        var g = new Game { Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Rating = 9.5, Developer = "S" };
        players.Add(p1); players.Add(p2); games.Add(g);
        stats.Add(new PlayerStat { PlayerId = p1.Id, GameId = g.Id, HoursPlayed = 2, Score = 50 });
        stats.Add(new PlayerStat { PlayerId = p2.Id, GameId = g.Id, HoursPlayed = 5, Score = 90 });
        stats.Add(new PlayerStat { PlayerId = p1.Id, GameId = g.Id, HoursPlayed = 1, Score = 60 });

        var report = new ReportService(players, games, stats);
        var top = report.TopPlayersByHours(3);

        Assert.Equal("Bob", top[0].PlayerName);
        Assert.Equal(5, top[0].TotalHours);
        Assert.Equal("Alice", top[1].PlayerName);
        Assert.Equal(3, top[1].TotalHours);
    }

    [Fact]
    public void TopScores_ReturnsHighestScoreFirst()
    {
        var pf = TempFile("players"); var gf = TempFile("games"); var sf = TempFile("stats");
        var players = new JsonRepository<Player>(pf);
        var games = new JsonRepository<Game>(gf);
        var stats = new JsonRepository<PlayerStat>(sf);
        var p = new Player { Name = "Alice", Email = "a@x.com", Level = 1 };
        var g = new Game { Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Rating = 9.5, Developer = "S" };
        players.Add(p); games.Add(g);
        stats.Add(new PlayerStat { PlayerId = p.Id, GameId = g.Id, HoursPlayed = 1, Score = 40 });
        stats.Add(new PlayerStat { PlayerId = p.Id, GameId = g.Id, HoursPlayed = 1, Score = 99 });
        stats.Add(new PlayerStat { PlayerId = p.Id, GameId = g.Id, HoursPlayed = 1, Score = 75 });

        var report = new ReportService(players, games, stats);
        var top = report.TopScores(3);

        Assert.Equal(99, top[0].Score);
        Assert.Equal(75, top[1].Score);
        Assert.Equal(40, top[2].Score);
    }

    [Fact]
    public void TopGamesByRating_ReturnsHighestRatedFirst()
    {
        var pf = TempFile("players"); var gf = TempFile("games"); var sf = TempFile("stats");
        var players = new JsonRepository<Player>(pf);
        var games = new JsonRepository<Game>(gf);
        var stats = new JsonRepository<PlayerStat>(sf);
        games.Add(new Game { Title = "A", Genre = "G", ReleaseYear = 2020, Rating = 7.0, Developer = "D" });
        games.Add(new Game { Title = "B", Genre = "G", ReleaseYear = 2020, Rating = 9.2, Developer = "D" });
        games.Add(new Game { Title = "C", Genre = "G", ReleaseYear = 2020, Rating = 8.1, Developer = "D" });

        var report = new ReportService(players, games, stats);
        var top = report.TopGamesByRating(2);

        Assert.Equal("B", top[0].Title);
        Assert.Equal("C", top[1].Title);
    }
}
