using BookLetterBackend.Data;
using BookLetterBackend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLetterBackend.Controllers;

/// <summary>
/// Жанри: перегляд, додавання (процедура dbo.insertGenre)
/// та оновлення описів книг жанру (процедура dbo.setDescription).
/// </summary>
[ApiController]
[Route("api/genres")]
[Produces("application/json")]
public class GenresController : ControllerBase
{
    private readonly LibraryContext _context;

    public GenresController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Повертає список жанрів з кількістю книг у кожному.
    /// </summary>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<GenreDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetGenresAsync(CancellationToken cancellationToken)
    {
        var genres = await _context.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GenreDto(g.GenreId, g.Name, g.Information, g.Books.Count))
            .ToListAsync(cancellationToken);

        return Ok(genres);
    }

    /// <summary>
    /// Повертає жанр з усіма його книгами.
    /// </summary>
    /// <param name="id">Ідентифікатор жанру.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType<GenreDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GenreDetailsDto>> GetGenreAsync(int id, CancellationToken cancellationToken)
    {
        var genre = await FindGenreDetailsAsync(id, cancellationToken);

        return genre is null ? GenreNotFound(id) : Ok(genre);
    }

    /// <summary>
    /// Додає новий жанр через збережену процедуру dbo.insertGenre.
    /// </summary>
    /// <remarks>
    /// Назва жанру унікальна: повторна назва призводить до помилки SQL Server,
    /// яка повертається як 409 Conflict.
    /// </remarks>
    /// <param name="request">Назва нового жанру.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpPost]
    [ProducesResponseType<GenreDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GenreDto>> CreateGenreAsync(
        CreateGenreRequest request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        await _context.Database.ExecuteSqlAsync($"EXEC dbo.insertGenre @new_name = {name}", cancellationToken);

        var genre = await _context.Genres
            .AsNoTracking()
            .Where(g => g.Name == name)
            .Select(g => new GenreDto(g.GenreId, g.Name, g.Information, g.Books.Count))
            .SingleAsync(cancellationToken);

        return Created($"/api/genres/{genre.GenreId}", genre);
    }

    /// <summary>
    /// Оновлює описи книг жанру через збережену процедуру dbo.setDescription.
    /// </summary>
    /// <remarks>
    /// Книгам з найменшим залишком процедура ставить опис «Мало книг залишилося»,
    /// з найбільшим — «Багато книг залишилося».
    /// </remarks>
    /// <param name="id">Ідентифікатор жанру.</param>
    /// <param name="cancellationToken">Токен скасування запиту.</param>
    [HttpPost("{id:int}/descriptions")]
    [ProducesResponseType<GenreDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GenreDetailsDto>> UpdateDescriptionsAsync(int id, CancellationToken cancellationToken)
    {
        var genreName = await _context.Genres
            .Where(g => g.GenreId == id)
            .Select(g => g.Name)
            .FirstOrDefaultAsync(cancellationToken);

        if (genreName is null)
        {
            return GenreNotFound(id);
        }

        await _context.Database.ExecuteSqlAsync(
            $"EXEC dbo.setDescription @genre_name = {genreName}",
            cancellationToken);

        return Ok(await FindGenreDetailsAsync(id, cancellationToken));
    }

    private Task<GenreDetailsDto?> FindGenreDetailsAsync(int id, CancellationToken cancellationToken) =>
        _context.Genres
            .AsNoTracking()
            .Where(g => g.GenreId == id)
            .Select(g => new GenreDetailsDto(
                g.GenreId,
                g.Name,
                g.Information,
                g.Books
                    .OrderBy(b => b.Title)
                    .Select(b => new GenreBookDto(b.BookId, b.Title, b.TotalCount, b.AvailableCount, b.Description))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    private ObjectResult GenreNotFound(int id) => Problem(
        statusCode: StatusCodes.Status404NotFound,
        title: "Жанр не знайдено",
        detail: $"Жанру з ідентифікатором #{id} не існує.");
}
