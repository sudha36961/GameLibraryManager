namespace GameLibraryManager.DTOs;

public record GameDto(
    string Title,
    string Genre,
    int ReleaseYear,
    double Rating,
    string Developer,
    Guid? Id = null);
