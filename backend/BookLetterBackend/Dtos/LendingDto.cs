namespace BookLetterBackend.Dtos;

/// <summary>
/// Видача книги з назвою книги та іменем читача.
/// </summary>
public record LendingDto(
    int LendingId,
    int TicketNo,
    int BookId,
    string BookTitle,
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
