namespace BookLetterBackend.Dtos;

/// <summary>
/// Рядок списку читачів з кількістю книг на руках.
/// </summary>
public record ReaderListItemDto(
    int ReaderId,
    string FullName,
    string? Phone,
    DateOnly RegisteredAt,
    int ActiveLendings,
    int OverdueLendings);
