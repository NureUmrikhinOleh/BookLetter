using System.ComponentModel.DataAnnotations.Schema;

namespace BookLetterBackend.Dtos;

/// <summary>
/// Рядок табличної функції dbo.authorsWithMostBooks().
/// </summary>
public class TopAuthorDto
{
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("surname")]
    public string Surname { get; set; } = string.Empty;

    [Column("total_books")]
    public int TotalBooks { get; set; }
}
