namespace BookLetterBackend.Dtos;

/// <summary>
/// Автор зі списком його книг.
/// </summary>
public record AuthorDto(
    int AuthorId,
    string Name,
    string Surname,
    int? BirthYear,
    IReadOnlyList<BookShortDto> Books);
