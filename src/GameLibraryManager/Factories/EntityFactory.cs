using GameLibraryManager.Domain;
using GameLibraryManager.DTOs;
using GameLibraryManager.Exceptions;

namespace GameLibraryManager.Factories;

public static class EntityFactory
{
    public static Game CreateGame(GameDto dto)
    {
        ValidateGame(dto);
        return new Game
        {
            Id = dto.Id ?? Guid.NewGuid(),
            Title = dto.Title.Trim(),
            Genre = dto.Genre.Trim(),
            ReleaseYear = dto.ReleaseYear,
            Rating = dto.Rating,
            Developer = dto.Developer.Trim()
        };
    }

    public static Player CreatePlayer(PlayerDto dto)
    {
        ValidatePlayer(dto);
        return new Player
        {
            Id = dto.Id ?? Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Level = dto.Level,
            JoinedAt = DateTime.UtcNow
        };
    }

    private static void ValidateGame(GameDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ValidationException("Title is required.");
        if (string.IsNullOrWhiteSpace(dto.Genre))
            throw new ValidationException("Genre is required.");
        if (dto.ReleaseYear < 1970 || dto.ReleaseYear > DateTime.Now.Year + 1)
            throw new ValidationException(
                $"Release year must be between 1970 and {DateTime.Now.Year + 1}.");
        if (dto.Rating < 0 || dto.Rating > 10)
            throw new ValidationException("Rating must be between 0 and 10.");
        if (string.IsNullOrWhiteSpace(dto.Developer))
            throw new ValidationException("Developer is required.");
    }

    private static void ValidatePlayer(PlayerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Name is required.");
        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
            throw new ValidationException("A valid email is required.");
        if (dto.Level < 1)
            throw new ValidationException("Level must be at least 1.");
    }
}
