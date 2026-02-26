using TicketSystem.Shared.Models.DTOs.Auth;

namespace TicketSystem.API.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<(AuthResponseDto? Response, string? Error)> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> GetCurrentUserAsync(string userId);
}
