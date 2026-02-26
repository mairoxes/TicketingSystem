using TicketSystem.Shared.Models.DTOs.Auth;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Client.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>?> LoginAsync(LoginDto dto);
    Task<ApiResponse<AuthResponseDto>?> RegisterAsync(RegisterDto dto);
    Task LogoutAsync();
}
