using BookLetterBackend.Data;
using BookLetterBackend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Controllers;

/// <summary>
/// Статистика: виклик скалярних і табличних функцій бази даних.
/// </summary>
[ApiController]
[Route("api/stats")]
[Produces("application/json")]
public class StatsController : ControllerBase
{
    private readonly LibraryContext _context;

    public StatsController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Скалярна функція dbo.countBooksBeforeYear: кількість книг, виданих до заданого року.
    /// </summary>
    /// <param name="year">Рік (не включно).</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("books-before-year")]
    [ProducesResponseType<ScalarFunctionResultDto<int>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ScalarFunctionResultDto<int>>> CountBooksBeforeYearAsync(
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        var count = await _context.Database
            .SqlQuery<int>($"SELECT dbo.countBooksBeforeYear({year}) AS [Value]")
            .SingleAsync(cancellationToken);

        return Ok(new ScalarFunctionResultDto<int>(
            "countBooksBeforeYear",
            new Dictionary<string, object?> { ["year"] = year },
            count));
    }

    /// <summary>
    /// Скалярна функція dbo.cntOfAuthors: кількість авторів жанру, які мають книги, видані після заданого року.
    /// </summary>
    /// <remarks>Якщо таких авторів немає, функція повертає рядок «Інформація відсутня».</remarks>
    /// <param name="year">Рік видання (не включно).</param>
    /// <param name="genre">Назва жанру.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("authors-count")]
    [ProducesResponseType<ScalarFunctionResultDto<string>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ScalarFunctionResultDto<string>>> CountAuthorsAsync(
        [FromQuery] int year,
        [FromQuery] string genre,
        CancellationToken cancellationToken)
    {
        var result = await _context.Database
            .SqlQuery<string>($"SELECT dbo.cntOfAuthors({year}, {genre}) AS [Value]")
            .SingleAsync(cancellationToken);

        return Ok(new ScalarFunctionResultDto<string>(
            "cntOfAuthors",
            new Dictionary<string, object?> { ["year"] = year, ["genre"] = genre },
            result));
    }

    /// <summary>
    /// Скалярна функція dbo.lessThanAvgAvailable: кількість книг із залишком, нижчим за середній.
    /// </summary>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("below-average")]
    [ProducesResponseType<ScalarFunctionResultDto<int>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ScalarFunctionResultDto<int>>> CountBelowAverageAsync(
        CancellationToken cancellationToken)
    {
        var count = await _context.Database
            .SqlQuery<int>($"SELECT dbo.lessThanAvgAvailable() AS [Value]")
            .SingleAsync(cancellationToken);

        return Ok(new ScalarFunctionResultDto<int>(
            "lessThanAvgAvailable",
            new Dictionary<string, object?>(),
            count));
    }

    /// <summary>
    /// Таблична функція dbo.authorsWithMostBooks(): автори з найбільшою кількістю книг.
    /// </summary>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("top-authors")]
    [ProducesResponseType<IReadOnlyList<TopAuthorDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TopAuthorDto>>> GetTopAuthorsAsync(
        CancellationToken cancellationToken)
    {
        var authors = await _context.Database
            .SqlQuery<TopAuthorDto>($"SELECT * FROM dbo.authorsWithMostBooks()")
            .ToListAsync(cancellationToken);

        return Ok(authors);
    }

    /// <summary>
    /// Таблична функція dbo.fn_LendingsOfEveryIthBook: видачі кожної i-ї книги заданого жанру.
    /// </summary>
    /// <param name="genre">Назва жанру.</param>
    /// <param name="step">Крок i (1 — усі книги, 2 — кожна друга тощо).</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("genre-lendings")]
    [ProducesResponseType<IReadOnlyList<GenreLendingDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GenreLendingDto>>> GetGenreLendingsAsync(
        [FromQuery] string genre,
        [FromQuery] int step,
        CancellationToken cancellationToken)
    {
        var lendings = await _context.Database
            .SqlQuery<GenreLendingDto>($"SELECT * FROM dbo.fn_LendingsOfEveryIthBook({genre}, {step})")
            .ToListAsync(cancellationToken);

        return Ok(lendings);
    }

    /// <summary>
    /// Таблична функція dbo.fn_EverySecondLentBook: кожна друга книга, яку видавали більше заданої кількості разів.
    /// </summary>
    /// <param name="minQuantity">Мінімальна сумарна кількість виданих примірників (не включно).</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("every-second-lent-book")]
    [ProducesResponseType<IReadOnlyList<LentBookDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LentBookDto>>> GetEverySecondLentBookAsync(
        [FromQuery] int minQuantity,
        CancellationToken cancellationToken)
    {
        var books = await _context.Database
            .SqlQuery<LentBookDto>($"SELECT * FROM dbo.fn_EverySecondLentBook({minQuantity})")
            .ToListAsync(cancellationToken);

        return Ok(books);
    }
}
