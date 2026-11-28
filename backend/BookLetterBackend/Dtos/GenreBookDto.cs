namespace BookLetterBackend.Dtos;

/// <summary>
/// Книга жанру з залишком і описом, який встановлює процедура setDescription.
/// </summary>
public record GenreBookDto(int BookId, string Title, int TotalCount, int AvailableCount, string? Description);
