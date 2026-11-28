namespace BookLetterBackend.Dtos;

/// <summary>
/// Короткі відомості про автора для вкладення в інші відповіді.
/// </summary>
public record AuthorShortDto(int AuthorId, string FullName);
