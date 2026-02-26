using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Shared.Models.DTOs.Auth;

public class RegisterDto
{
    [Required]
    public string Username { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = null!;

    [Required]
    public string FullName { get; set; } = null!;
}
