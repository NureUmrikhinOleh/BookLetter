using System;
using System.Collections.Generic;

namespace BookLetterBackend.Models;

public partial class Reader
{
    public int ReaderId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public DateOnly RegisteredAt { get; set; }

    public virtual ICollection<Lending> Lendings { get; set; } = new List<Lending>();
}
