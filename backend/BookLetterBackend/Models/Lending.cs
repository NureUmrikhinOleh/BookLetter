using System;
using System.Collections.Generic;

namespace BookLetterBackend.Models;

public partial class Lending
{
    public int LendingId { get; set; }

    public int TicketNo { get; set; }

    public int BookId { get; set; }

    public int ReaderId { get; set; }

    public int Quantity { get; set; }

    public DateOnly LendingDate { get; set; }

    public DateOnly DueDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Reader Reader { get; set; } = null!;
}
