using GameLibraryManager.Domain;
using GameLibraryManager.DTOs;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using Xunit;

namespace GameLibraryManager.Tests;

public class PlayerServiceTests
{
    private static PlayerService CreateService(out string tempFile)
    {
        tempFile = Path.Combine(Path.GetTempPath(), $"players_{Guid.NewGuid():N}.json");
        return new PlayerService(new JsonRepository<Player>(tempFile));
    }

    [Fact]
    public void Add_ValidPlayer_ReturnsPlayerWithId()
    {
        var service = CreateService(out var file);
        var result = service.Add(new PlayerDto("Alice", "alice@example.com", 5));
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Alice", result.Name);
        File.Delete(file);
    }

    [Fact]
    public void Add_DuplicateEmail_ThrowsDuplicateEntityException()
    {
        var service = CreateService(out var file);
        service.Add(new PlayerDto("Alice", "alice@example.com", 5));
        Assert.Throws<DuplicateEntityException>(() =>
            service.Add(new PlayerDto("Bob", "ALICE@example.com", 3)));
        File.Delete(file);
    }

    [Fact]
    public void Add_InvalidEmail_ThrowsValidationException()
    {
        var service = CreateService(out var file);
        Assert.Throws<ValidationException>(() =>
            service.Add(new PlayerDto("Alice", "not-an-email", 5)));
        File.Delete(file);
    }
}
