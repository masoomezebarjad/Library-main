using System;
using System.Collections.Generic;

namespace Library.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public string? Mobile { get; set; }

    public string UserName { get; set; } = null!;

    public DateTime RegistrationDate { get; set; }

    public string NationalCode { get; set; } = null!;

    public int? MemberCode { get; set; }

    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
