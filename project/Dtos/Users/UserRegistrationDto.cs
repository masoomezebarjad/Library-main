using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace Library.Dtos;

public class UserRegistrationDto
{
    [Required]
    public string Name { get; set; } = null!;
    public string? Moblie { get; set; }
    [Required]
    public string UserName { get; set; } = null!;
    [Required]
    public string Email { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
    [Required]
    public string NationalCode { get; set; } = null!; 
}
