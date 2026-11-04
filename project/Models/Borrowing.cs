using System;
using System.Collections.Generic;

namespace Library.Models;

public partial class Borrowing
{
    public int BorrowingId { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public DateTime BorrowingDate { get; set; }

    public DateTime? ReturningDate { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
