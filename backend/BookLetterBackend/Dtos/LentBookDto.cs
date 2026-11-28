using System.ComponentModel.DataAnnotations.Schema;

namespace BookLetterBackend.Dtos;

/// <summary>
/// Рядок табличної функції dbo.fn_EverySecondLentBook(@min_quantity).
/// </summary>
public class LentBookDto
{
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("lent_quantity")]
    public int LentQuantity { get; set; }

    [Column("year")]
    public int? Year { get; set; }

    [Column("available_count")]
    public int AvailableCount { get; set; }
}
