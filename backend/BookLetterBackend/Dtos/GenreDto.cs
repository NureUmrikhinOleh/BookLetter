namespace BookLetterBackend.Dtos;

/// <summary>
/// Рядок списку жанрів.
/// </summary>
public record GenreDto(int GenreId, string Name, string? Information, int BooksCount);
