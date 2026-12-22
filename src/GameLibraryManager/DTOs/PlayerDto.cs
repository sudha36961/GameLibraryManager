namespace GameLibraryManager.DTOs;

public record PlayerDto(
    string Name,
    string Email,
    int Level,
    int? Id = null);
