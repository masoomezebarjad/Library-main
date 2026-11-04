using System.ComponentModel.DataAnnotations;
namespace Library.Dtos;

public class ResponseBookDto
{
    [Required]
    public string BookName { get; set; } = null!;
    [Required]
    public string AuthorName { get; set; } = null!;
    public DateOnly? PublishedDate { get; set; }
    public bool IsExist { get; set; }
}
