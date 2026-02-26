using Microsoft.AspNetCore.Mvc;
using TicketSystem.BFF.Services;
using TicketSystem.Shared.Models.DTOs.Auth;

namespace TicketSystem.BFF.Controllers;

[ApiController]
[Route("bff/auth")]
public class AuthController : ControllerBase
{
    private readonly ApiClient _api;

    public AuthController(ApiClient api)
    {
        _api = api;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        return await _api.PostAsync("api/auth/login", dto);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        return await _api.PostAsync("api/auth/register", dto);
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        return await _api.GetAsync("api/auth/me");
    }
}
