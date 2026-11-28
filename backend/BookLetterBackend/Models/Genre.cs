using System;
using System.Collections.Generic;

namespace BookLetterBackend.Models;

public partial class Genre
{
    public int GenreId { get; set; }

    public string Name { get; set; } = null!;

    public string? Information { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
