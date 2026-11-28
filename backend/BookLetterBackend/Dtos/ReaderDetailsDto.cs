namespace BookLetterBackend.Dtos;

/// <summary>
/// Картка читача з усією історією його видач.
/// </summary>
public record ReaderDetailsDto(
    int ReaderId,
    string FullName,
    string? Phone,
    DateOnly RegisteredAt,
    IReadOnlyList<LendingDto> Lendings);
