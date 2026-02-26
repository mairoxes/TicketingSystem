using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Auth;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterDto dto)
    {
        var (response, error) = await _authService.RegisterAsync(dto);
        if (response == null)
            return BadRequest(ApiResponse<AuthResponseDto>.Fail(error!));

        return Ok(ApiResponse<AuthResponseDto>.Ok(response));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        if (response == null)
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Invalid username or password"));

        return Ok(ApiResponse<AuthResponseDto>.Ok(response));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var response = await _authService.GetCurrentUserAsync(userId);
        if (response == null)
            return NotFound(ApiResponse<AuthResponseDto>.Fail("User not found"));

        return Ok(ApiResponse<AuthResponseDto>.Ok(response));
    }
}
