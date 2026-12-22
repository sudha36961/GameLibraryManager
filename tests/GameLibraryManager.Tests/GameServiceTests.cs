using GameLibraryManager.Domain;
using GameLibraryManager.DTOs;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using Xunit;

namespace GameLibraryManager.Tests;

public class GameServiceTests
{
    private static GameService CreateService(out string tempFile)
    {
        tempFile = Path.Combine(Path.GetTempPath(), $"games_{Guid.NewGuid():N}.json");
        return new GameService(new JsonRepository<Game>(tempFile));
    }

    [Fact]
    public void Add_ValidGame_ReturnsGameWithId()
    {
        var service = CreateService(out var file);
        var dto = new GameDto("Hades", "Roguelike", 2020, 9.5, "Supergiant");
        var result = service.Add(dto);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Hades", result.Title);
        File.Delete(file);
    }

    [Fact]
    public void Add_DuplicateTitle_ThrowsDuplicateEntityException()
    {
        var service = CreateService(out var file);
        service.Add(new GameDto("Hades", "Roguelike", 2020, 9.5, "Supergiant"));
        Assert.Throws<DuplicateEntityException>(() =>
            service.Add(new GameDto("hades", "Action", 2021, 8.0, "X")));
        File.Delete(file);
    }

    [Theory]
    [InlineData("", "Genre", 2020, 9.0, "Dev")]
    [InlineData("Title", "", 2020, 9.0, "Dev")]
    [InlineData("Title", "Genre", 1900, 9.0, "Dev")]
    [InlineData("Title", "Genre", 2020, 11.0, "Dev")]
    [InlineData("Title", "Genre", 2020, 9.0, "")]
    public void Add_InvalidGame_ThrowsValidationException(
        string t, string g, int y, double r, string d)
    {
        var service = CreateService(out var file);
        Assert.Throws<ValidationException>(() =>
            service.Add(new GameDto(t, g, y, r, d)));
        File.Delete(file);
    }

    [Fact]
    public void Update_NonExistingId_ThrowsEntityNotFoundException()
    {
        var service = CreateService(out var file);
        var dto = new GameDto("X", "Y", 2020, 5, "Z", Guid.NewGuid());
        Assert.Throws<EntityNotFoundException>(() => service.Update(dto));
        File.Delete(file);
    }

    [Fact]
    public void Persistence_ReloadFromDisk_PreservesData()
    {
        var file = Path.Combine(Path.GetTempPath(), $"games_{Guid.NewGuid():N}.json");
        var service1 = new GameService(new JsonRepository<Game>(file));
        service1.Add(new GameDto("Celeste", "Platformer", 2018, 9.2, "Maddy"));

        var service2 = new GameService(new JsonRepository<Game>(file));
        var loaded = service2.GetAll();

        Assert.Single(loaded);
        Assert.Equal("Celeste", loaded[0].Title);
        File.Delete(file);
    }
}
