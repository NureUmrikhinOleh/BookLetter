using System.Linq.Expressions;
using BookLetterBackend.Data;
using BookLetterBackend.Dtos;
using BookLetterBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Controllers;

/// <summary>
/// Видача книг читачам (процедура dbo.issueBook) і повернення книг.
/// </summary>
[ApiController]
[Route("api/lendings")]
[Produces("application/json")]
public class LendingsController : ControllerBase
{
    private static readonly Expression<Func<Lending, LendingDto>> s_toDto = l => new LendingDto(
        l.LendingId,
        l.TicketNo,
        l.BookId,
        l.Book.Title,
        l.ReaderId,
        l.Reader.FullName,
        l.Quantity,
        l.LendingDate,
        l.DueDate,
        l.ReturnDate);

    private readonly LibraryContext _context;

    public LendingsController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Повертає список видач, найновіші першими.
    /// </summary>
    /// <param name="activeOnly">Лише неповернуті видачі.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LendingDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LendingDto>>> GetLendingsAsync(
        [FromQuery] bool activeOnly,
        CancellationToken cancellationToken)
    {
        var query = _context.Lendings.AsNoTracking();

        if (activeOnly)
        {
            query = query.Where(l => l.ReturnDate == null);
        }

        var lendings = await query
            .OrderByDescending(l => l.LendingDate)
            .ThenByDescending(l => l.LendingId)
            .Select(s_toDto)
            .ToListAsync(cancellationToken);

        return Ok(lendings);
    }

    /// <summary>
    /// Повертає одну видачу.
    /// </summary>
    /// <param name="id">Ідентифікатор видачі.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<LendingDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LendingDto>> GetLendingAsync(int id, CancellationToken cancellationToken)
    {
        var lending = await FindLendingDtoAsync(id, cancellationToken);

        return lending is null ? LendingNotFound(id) : Ok(lending);
    }

    /// <summary>
    /// Видає книгу читачу через збережену процедуру dbo.issueBook.
    /// </summary>
    /// <remarks>
    /// Процедура перевіряє параметри і генерує THROW 50001, якщо книги чи читача не існує,
    /// кількість некоректна або примірників недостатньо. Тригер tr_Lendings_Stock
    /// зменшує available_count книги.
    /// </remarks>
    /// <param name="request">Параметри видачі.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpPost]
    [ProducesResponseType<LendingDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LendingDto>> IssueBookAsync(
        IssueBookRequest request,
        CancellationToken cancellationToken)
    {
        // EXEC не можна загорнути в підзапит, тому спершу ToListAsync, а потім Single
        var results = await _context.Database
            .SqlQuery<IssueBookResult>($"""
                EXEC dbo.issueBook
                    @book_id = {request.BookId},
                    @reader_id = {request.ReaderId},
                    @quantity = {request.Quantity},
                    @days = {request.Days},
                    @ticket_no = {request.TicketNo}
                """)
            .ToListAsync(cancellationToken);

        var lendingId = results.Single().LendingId;
        var lending = await FindLendingDtoAsync(lendingId, cancellationToken);

        return Created($"/api/lendings/{lendingId}", lending);
    }

    /// <summary>
    /// Позначає видачу як повернену (return_date = сьогодні).
    /// </summary>
    /// <remarks>
    /// Тригер tr_Lendings_Stock повертає примірники на склад,
    /// а tr_LendingsLogging записує зміну в LendingsLogs.
    /// </remarks>
    /// <param name="id">Ідентифікатор видачі.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpPut("{id:int}/return")]
    [ProducesResponseType<LendingDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LendingDto>> ReturnBookAsync(int id, CancellationToken cancellationToken)
    {
        var lending = await _context.Lendings.FindAsync([id], cancellationToken);

        if (lending is null)
        {
            return LendingNotFound(id);
        }

        if (lending.ReturnDate is not null)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Книгу вже повернуто",
                detail: $"Видачу #{id} закрито {lending.ReturnDate:dd.MM.yyyy}.");
        }

        lending.ReturnDate = DateOnly.FromDateTime(DateTime.Today);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(await FindLendingDtoAsync(id, cancellationToken));
    }

    private Task<LendingDto?> FindLendingDtoAsync(int id, CancellationToken cancellationToken) =>
        _context.Lendings
            .AsNoTracking()
            .Where(l => l.LendingId == id)
            .Select(s_toDto)
            .FirstOrDefaultAsync(cancellationToken);

    private ObjectResult LendingNotFound(int id) => Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Видачу не знайдено",
        detail: $"Видачі з ідентифікатором #{id} не існує.");
}
