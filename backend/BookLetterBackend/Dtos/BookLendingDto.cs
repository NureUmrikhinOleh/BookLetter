namespace BookLetterBackend.Dtos;

/// <summary>
/// Одна видача книги разом з даними читача.
/// </summary>
public record BookLendingDto(
    int LendingId,
    int TicketNo,
    int ReaderId,
    string ReaderName,
    int Quantity,
    DateOnly LendingDate,
    DateOnly DueDate,
    DateOnly? ReturnDate)
{
    public bool IsReturned => ReturnDate is not null;

    public bool IsOverdue => !IsReturned && DueDate < DateOnly.FromDateTime(DateTime.Today);
}
