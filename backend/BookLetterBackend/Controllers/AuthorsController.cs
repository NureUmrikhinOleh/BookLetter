using BookLetterBackend.Data;
using BookLetterBackend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Controllers;

/// <summary>
/// Автори та їхні книги.
/// </summary>
[ApiController]
[Route("api/authors")]
[Produces("application/json")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryContext _context;

    public AuthorsController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Повертає список авторів з їхніми книгами.
    /// </summary>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AuthorDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AuthorDto>>> GetAuthorsAsync(CancellationToken cancellationToken)
    {
        var authors = await _context.Authors
            .AsNoTracking()
            .OrderBy(a => a.Surname)
            .ThenBy(a => a.Name)
            .Select(a => new AuthorDto(
                a.AuthorId,
                a.Name,
                a.Surname,
                a.BirthYear,
                a.Books
                    .OrderBy(b => b.Title)
                    .Select(b => new BookShortDto(b.BookId, b.Title, b.Year))
                    .ToList()))
            .ToListAsync(cancellationToken);

        return Ok(authors);
    }
}
