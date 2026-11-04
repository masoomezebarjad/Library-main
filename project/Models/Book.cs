using System;
using System.Collections.Generic;

namespace Library.Models;

public partial class Book
{
    public int Id { get; set; }

    public string BookName { get; set; } = null!;

    public string AuthorName { get; set; } = null!;

    public DateOnly? PublishedDate { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
