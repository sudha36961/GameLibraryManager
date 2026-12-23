using GameLibraryManager.Algorithms;
using GameLibraryManager.Domain;
using Xunit;

namespace GameLibraryManager.Tests;

public class AlgorithmTests
{
    private static List<Game> SampleGames() => new()
    {
        new Game { Id = 1, Title = "Zelda",     Genre = "Adventure", Rating = 9.0, ReleaseYear = 2017, Developer = "Nintendo" },
        new Game { Id = 2, Title = "Alpha",     Genre = "Action",    Rating = 7.5, ReleaseYear = 2015, Developer = "Dev" },
        new Game { Id = 3, Title = "Minecraft", Genre = "Sandbox",   Rating = 8.5, ReleaseYear = 2011, Developer = "Mojang" }
    };

    [Fact]
    public void BubbleSortGamesByTitle_MatchesLinqOrderBy()
    {
        var manual = ManualAlgorithms.BubbleSortGamesByTitle(SampleGames());
        var linq = SampleGames().OrderBy(g => g.Title, StringComparer.OrdinalIgnoreCase).ToList();

        Assert.Equal(linq.Select(g => g.Title), manual.Select(g => g.Title));
    }

    [Fact]
    public void BubbleSortGamesByRatingDesc_MatchesLinqOrderByDescending()
    {
        var manual = ManualAlgorithms.BubbleSortGamesByRatingDesc(SampleGames());
        var linq = SampleGames().OrderByDescending(g => g.Rating).ToList();

        Assert.Equal(linq.Select(g => g.Rating), manual.Select(g => g.Rating));
    }

    [Fact]
    public void LinearSearchGamesByTitle_FindsCaseInsensitive()
    {
        var results = ManualAlgorithms.LinearSearchGamesByTitle(SampleGames(), "zel");
        Assert.Single(results);
        Assert.Equal("Zelda", results[0].Title);
    }

    [Fact]
    public void LinearSearchPlayerById_ReturnsCorrectPlayer()
    {
        var players = new List<Player>
        {
            new Player { Id = 1, Name = "Alice", Email = "a@x.com", Level = 1 },
            new Player { Id = 2, Name = "Bob",   Email = "b@x.com", Level = 2 }
        };
        var found = ManualAlgorithms.LinearSearchPlayerById(players, 2);
        Assert.NotNull(found);
        Assert.Equal("Bob", found!.Name);

        var missing = ManualAlgorithms.LinearSearchPlayerById(players, 99);
        Assert.Null(missing);
    }
}
