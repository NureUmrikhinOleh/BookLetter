using System.ComponentModel.DataAnnotations.Schema;

namespace BookLetterBackend.Dtos;

/// <summary>
/// Рядок табличної функції dbo.fn_LendingsOfEveryIthBook(@genre_name, @i).
/// </summary>
public class GenreLendingDto
{
    /// <summary>Порядковий номер книги в жанрі.</summary>
    [Column("book_no")]
    public int BookNo { get; set; }

    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("reader")]
    public string Reader { get; set; } = string.Empty;

    [Column("ticket_no")]
    public int TicketNo { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("lending_date")]
    public DateOnly LendingDate { get; set; }

    [Column("return_date")]
    public DateOnly? ReturnDate { get; set; }
}
