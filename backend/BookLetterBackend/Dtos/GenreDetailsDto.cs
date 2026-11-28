namespace BookLetterBackend.Dtos;

/// <summary>
/// Жанр з усіма його книгами.
/// </summary>
public record GenreDetailsDto(int GenreId, string Name, string? Information, IReadOnlyList<GenreBookDto> Books);
