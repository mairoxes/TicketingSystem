using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Shared.Models.DTOs.Auth;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
