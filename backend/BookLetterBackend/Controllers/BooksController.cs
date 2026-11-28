using BookLetterBackend.Data;
using BookLetterBackend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Controllers;

/// <summary>
/// Каталог книг і картка окремої книги.
/// </summary>
[ApiController]
[Route("api/books")]
[Produces("application/json")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Повертає каталог книг з авторами та жанрами.
    /// </summary>
    /// <param name="search">Частина назви книги (необов'язково).</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BookListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookListItemDto>>> GetBooksAsync(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = _context.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = search.Trim();
            query = query.Where(b => b.Title.Contains(pattern));
        }

        var books = await query
            .OrderBy(b => b.Title)
            .Select(b => new BookListItemDto(
                b.BookId,
                b.Title,
                b.Year,
                b.TotalCount,
                b.AvailableCount,
                b.Authors
                    .OrderBy(a => a.Surname)
                    .Select(a => a.Name + " " + a.Surname)
                    .ToList(),
                b.Genres
                    .OrderBy(g => g.Name)
                    .Select(g => g.Name)
                    .ToList()))
            .ToListAsync(cancellationToken);

        return Ok(books);
    }

    /// <summary>
    /// Повертає картку книги: інформацію про книгу, авторів, жанри та всі її видачі.
    /// </summary>
    /// <param name="id">Ідентифікатор книги.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<BookDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDetailsDto>> GetBookAsync(int id, CancellationToken cancellationToken)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Where(b => b.BookId == id)
            .Select(b => new BookDetailsDto(
                b.BookId,
                b.Title,
                b.Year,
                b.TotalCount,
                b.AvailableCount,
                b.Description,
                b.Authors
                    .OrderBy(a => a.Surname)
                    .Select(a => new AuthorShortDto(a.AuthorId, a.Name + " " + a.Surname))
                    .ToList(),
                b.Genres
                    .OrderBy(g => g.Name)
                    .Select(g => new GenreShortDto(g.GenreId, g.Name))
                    .ToList(),
                b.Lendings
                    .OrderByDescending(l => l.LendingDate)
                    .ThenByDescending(l => l.LendingId)
                    .Select(l => new BookLendingDto(
                        l.LendingId,
                        l.TicketNo,
                        l.ReaderId,
                        l.Reader.FullName,
                        l.Quantity,
                        l.LendingDate,
                        l.DueDate,
                        l.ReturnDate))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (book is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Книгу не знайдено",
                detail: $"Книги з ідентифікатором #{id} не існує.");
        }

        return Ok(book);
    }
}
