using System;
using System.Collections.Generic;

namespace BookLetterBackend.Models;

public partial class Book
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public int? Year { get; set; }

    public int TotalCount { get; set; }

    public int AvailableCount { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Lending> Lendings { get; set; } = new List<Lending>();

    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
