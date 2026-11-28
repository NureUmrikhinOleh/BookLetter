namespace BookLetterBackend.Dtos;

/// <summary>
/// Короткі відомості про книгу для вкладення в інші відповіді.
/// </summary>
public record BookShortDto(int BookId, string Title, int? Year);
