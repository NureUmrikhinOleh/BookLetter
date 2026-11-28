using BookLetterBackend.Data;
using BookLetterBackend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Controllers;

/// <summary>
/// Читачі бібліотеки та їхні видачі.
/// </summary>
[ApiController]
[Route("api/readers")]
[Produces("application/json")]
public class ReadersController : ControllerBase
{
    private readonly LibraryContext _context;

    public ReadersController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Повертає список читачів з кількістю неповернутих і прострочених видач.
    /// </summary>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ReaderListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReaderListItemDto>>> GetReadersAsync(
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var readers = await _context.Readers
            .AsNoTracking()
            .OrderBy(r => r.FullName)
            .Select(r => new ReaderListItemDto(
                r.ReaderId,
                r.FullName,
                r.Phone,
                r.RegisteredAt,
                r.Lendings.Count(l => l.ReturnDate == null),
                r.Lendings.Count(l => l.ReturnDate == null && l.DueDate < today)))
            .ToListAsync(cancellationToken);

        return Ok(readers);
    }

    /// <summary>
    /// Повертає картку читача з історією видач.
    /// </summary>
    /// <param name="id">Ідентифікатор читача.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ReaderDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReaderDetailsDto>> GetReaderAsync(int id, CancellationToken cancellationToken)
    {
        var reader = await _context.Readers
            .AsNoTracking()
            .Where(r => r.ReaderId == id)
            .Select(r => new ReaderDetailsDto(
                r.ReaderId,
                r.FullName,
                r.Phone,
                r.RegisteredAt,
                r.Lendings
                    .OrderByDescending(l => l.LendingDate)
                    .ThenByDescending(l => l.LendingId)
                    .Select(l => new LendingDto(
                        l.LendingId,
                        l.TicketNo,
                        l.BookId,
                        l.Book.Title,
                        l.ReaderId,
                        r.FullName,
                        l.Quantity,
                        l.LendingDate,
                        l.DueDate,
                        l.ReturnDate))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (reader is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Читача не знайдено",
                detail: $"Читача з ідентифікатором #{id} не існує.");
        }

        return Ok(reader);
    }
}
