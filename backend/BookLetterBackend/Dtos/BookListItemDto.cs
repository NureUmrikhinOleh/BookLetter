namespace BookLetterBackend.Dtos;

/// <summary>
/// Рядок каталогу книг.
/// </summary>
public record BookListItemDto(
    int BookId,
    string Title,
    int? Year,
    int TotalCount,
    int AvailableCount,
    IReadOnlyList<string> Authors,
    IReadOnlyList<string> Genres);
