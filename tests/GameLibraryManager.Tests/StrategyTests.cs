using GameLibraryManager.Domain;
using GameLibraryManager.Strategies;
using Xunit;

namespace GameLibraryManager.Tests;

public class StrategyTests
{
    private static IEnumerable<Game> SampleGames() => new[]
    {
        new Game { Title = "Zelda",     Genre = "Adventure", Rating = 9.0 },
        new Game { Title = "Alpha",     Genre = "Action",    Rating = 7.5 },
        new Game { Title = "Minecraft", Genre = "Sandbox",   Rating = 8.5 }
    };

    [Fact]
    public void GameTitleAscSort_OrdersAlphabetically()
    {
        var sorted = new GameTitleAscSort().Sort(SampleGames()).ToList();
        Assert.Equal("Alpha", sorted[0].Title);
        Assert.Equal("Minecraft", sorted[1].Title);
        Assert.Equal("Zelda", sorted[2].Title);
    }

    [Fact]
    public void GameRatingDescSort_OrdersByRatingDescending()
    {
        var sorted = new GameRatingDescSort().Sort(SampleGames()).ToList();
        Assert.Equal(9.0, sorted[0].Rating);
        Assert.Equal(7.5, sorted[2].Rating);
    }

    [Fact]
    public void GameGenreSearch_FindsCaseInsensitive()
    {
        var results = new GameGenreSearch()
            .Search(SampleGames(), "adventure").ToList();
        Assert.Single(results);
        Assert.Equal("Zelda", results[0].Title);
    }

    [Fact]
    public void GameTitleSearch_EmptyQuery_ReturnsAll()
    {
        var results = new GameTitleSearch().Search(SampleGames(), "").ToList();
        Assert.Equal(3, results.Count);
    }
}
