namespace BookLetterBackend.Dtos;

/// <summary>
/// Параметри процедури dbo.issueBook.
/// </summary>
/// <remarks>
/// Значення навмисно не перевіряються атрибутами валідації: перевірку виконує
/// сама процедура і в разі помилки генерує виключення THROW 50001.
/// </remarks>
/// <param name="BookId">Ідентифікатор книги.</param>
/// <param name="ReaderId">Ідентифікатор читача.</param>
/// <param name="Quantity">Кількість примірників.</param>
/// <param name="Days">Строк видачі в днях.</param>
/// <param name="TicketNo">Номер квитка; якщо не задано, процедура згенерує його сама.</param>
public record IssueBookRequest(int BookId, int ReaderId, int Quantity = 1, int Days = 14, int? TicketNo = null);
