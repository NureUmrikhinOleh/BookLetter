using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BookLetterBackend.Infrastructure;

/// <summary>
/// Перетворює виключення, згенеровані на боці SQL Server (THROW у процедурах і тригерах,
/// порушення обмежень), на відповідь ProblemDetails з текстом помилки з бази даних.
/// </summary>
public sealed class SqlExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<SqlExceptionHandler> _logger;

    public SqlExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<SqlExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // EF Core загортає SqlException у DbUpdateException під час SaveChanges
        if (FindSqlException(exception) is not { } sqlException)
        {
            return false;
        }

        var (statusCode, title) = Classify(sqlException.Number);
        if (statusCode is null)
        {
            return false;
        }

        _logger.LogWarning("SQL Server error {Number}: {Message}", sqlException.Number, sqlException.Message);

        httpContext.Response.StatusCode = statusCode.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = sqlException.Message,
                Extensions = { ["sqlErrorNumber"] = sqlException.Number }
            }
        });
    }

    private static SqlException? FindSqlException(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException sqlException)
            {
                return sqlException;
            }
        }

        return null;
    }

    private static (int? StatusCode, string Title) Classify(int errorNumber) => errorNumber switch
    {
        SqlErrorNumbers.IssueBookValidation => (StatusCodes.Status400BadRequest, "Видачу неможливо виконати"),
        SqlErrorNumbers.InvalidGenreName => (StatusCodes.Status400BadRequest, "Некоректна назва жанру"),
        SqlErrorNumbers.NotEnoughCopies => (StatusCodes.Status409Conflict, "Недостатньо примірників"),
        SqlErrorNumbers.OutsideWorkingHours => (StatusCodes.Status409Conflict, "Операція заборонена в цей час"),
        SqlErrorNumbers.UniqueConstraintViolation or SqlErrorNumbers.UniqueIndexViolation
            => (StatusCodes.Status409Conflict, "Такий запис уже існує"),
        SqlErrorNumbers.ConstraintViolation => (StatusCodes.Status409Conflict, "Порушено обмеження цілісності даних"),
        SqlErrorNumbers.StringTruncation => (StatusCodes.Status400BadRequest, "Значення занадто довге"),
        >= SqlErrorNumbers.FirstUserDefined => (StatusCodes.Status400BadRequest, "Помилка бази даних"),
        _ => (null, string.Empty)
    };
}
