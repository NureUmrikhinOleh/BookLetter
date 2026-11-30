namespace BookLetterBackend.Infrastructure;

/// <summary>
/// Номери помилок SQL Server, які застосунок обробляє окремо.
/// </summary>
public static class SqlErrorNumbers
{
    /// <summary>Користувацьке виключення з процедури issueBook (THROW 50001).</summary>
    public const int IssueBookValidation = 50001;

    /// <summary>Тригер tr_Books_WorkingTimeGuard: додавання книг поза робочим часом (THROW 50002).</summary>
    public const int OutsideWorkingHours = 50002;

    /// <summary>Користувацьке виключення з процедури insertGenre: некоректна назва жанру (THROW 50003).</summary>
    public const int InvalidGenreName = 50003;

    /// <summary>Тригер tr_Lendings_Stock: недостатньо примірників (THROW 50010).</summary>
    public const int NotEnoughCopies = 50010;

    /// <summary>Порушення UNIQUE / PRIMARY KEY обмеження.</summary>
    public const int UniqueConstraintViolation = 2627;

    /// <summary>Порушення унікального індексу.</summary>
    public const int UniqueIndexViolation = 2601;

    /// <summary>Порушення FOREIGN KEY або CHECK обмеження.</summary>
    public const int ConstraintViolation = 547;

    /// <summary>Рядок або двійкові дані будуть обрізані.</summary>
    public const int StringTruncation = 2628;

    /// <summary>Нижня межа номерів користувацьких повідомлень SQL Server.</summary>
    public const int FirstUserDefined = 50000;
}
