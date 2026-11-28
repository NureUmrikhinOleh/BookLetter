namespace BookLetterBackend.Dtos;

/// <summary>
/// Картка книги: дані книги, її автори, жанри та історія видач.
/// </summary>
public record BookDetailsDto(
    int BookId,
    string Title,
    int? Year,
    int TotalCount,
    int AvailableCount,
    string? Description,
    IReadOnlyList<AuthorShortDto> Authors,
    IReadOnlyList<GenreShortDto> Genres,
    IReadOnlyList<BookLendingDto> Lendings)
{
    public int LentOutCount => TotalCount - AvailableCount;
}
