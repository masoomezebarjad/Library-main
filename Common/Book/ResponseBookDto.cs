using System.ComponentModel.DataAnnotations;
namespace Library.Common.Book;

public class ResponseBookDto
{
    [Required]
    public string BookName { get; set; } = null!;
    public string? AuthorName { get; set; }
    public DateOnly? PublishedDate { get; set; }
    [Required]
    public bool IsExist { get; set; }
}
