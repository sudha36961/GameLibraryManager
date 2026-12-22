using GameLibraryManager.Domain;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using Xunit;

namespace GameLibraryManager.Tests;

public class PlayerStatServiceTests
{
    [Fact]
    public void Record_ValidSession_ReturnsStat()
    {
        var statRepo = new JsonRepository<PlayerStat>(Path.Combine(Path.GetTempPath(), $"stats_{Guid.NewGuid():N}.json"));
        var playerRepo = new JsonRepository<Player>(Path.Combine(Path.GetTempPath(), $"players_{Guid.NewGuid():N}.json"));
        var gameRepo = new JsonRepository<Game>(Path.Combine(Path.GetTempPath(), $"games_{Guid.NewGuid():N}.json"));
        var player = new Player { Name = "Alice", Email = "alice@example.com", Level = 1 };
        var game = new Game { Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Rating = 9.5, Developer = "Supergiant" };
        playerRepo.Add(player);
        gameRepo.Add(game);

        var service = new PlayerStatService(statRepo, playerRepo, gameRepo);
        var stat = service.Record(player.Id, game.Id, 2.5, 100);

        Assert.Equal(player.Id, stat.PlayerId);
        Assert.Equal(2.5, stat.HoursPlayed);
    }

    [Fact]
    public void Record_UnknownPlayer_ThrowsEntityNotFoundException()
    {
        var statRepo = new JsonRepository<PlayerStat>(Path.Combine(Path.GetTempPath(), $"stats_{Guid.NewGuid():N}.json"));
        var playerRepo = new JsonRepository<Player>(Path.Combine(Path.GetTempPath(), $"players_{Guid.NewGuid():N}.json"));
        var gameRepo = new JsonRepository<Game>(Path.Combine(Path.GetTempPath(), $"games_{Guid.NewGuid():N}.json"));
        var service = new PlayerStatService(statRepo, playerRepo, gameRepo);

        Assert.Throws<EntityNotFoundException>(() => service.Record(Guid.NewGuid(), Guid.NewGuid(), 1, 10));
    }

    [Fact]
    public void Record_NegativeHours_ThrowsValidationException()
    {
        var statRepo = new JsonRepository<PlayerStat>(Path.Combine(Path.GetTempPath(), $"stats_{Guid.NewGuid():N}.json"));
        var playerRepo = new JsonRepository<Player>(Path.Combine(Path.GetTempPath(), $"players_{Guid.NewGuid():N}.json"));
        var gameRepo = new JsonRepository<Game>(Path.Combine(Path.GetTempPath(), $"games_{Guid.NewGuid():N}.json"));
        var player = new Player { Name = "Alice", Email = "alice@example.com", Level = 1 };
        var game = new Game { Title = "Hades", Genre = "Roguelike", ReleaseYear = 2020, Rating = 9.5, Developer = "Supergiant" };
        playerRepo.Add(player);
        gameRepo.Add(game);

        var service = new PlayerStatService(statRepo, playerRepo, gameRepo);
        Assert.Throws<ValidationException>(() => service.Record(player.Id, game.Id, -1, 10));
    }
}
