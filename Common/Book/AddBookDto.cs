using System.ComponentModel.DataAnnotations;
namespace Library.Common.Book;

public class AddBookDto
{
    [Required]
    public string BookName { get; set; } = null!;
    public string? AuthorName { get; set; }
    public DateOnly? PublishedDate { get; set; }
}
