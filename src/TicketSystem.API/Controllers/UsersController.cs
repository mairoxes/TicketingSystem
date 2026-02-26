using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepo;

    public UsersController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<object>>>> GetAll()
    {
        var users = await _userRepo.GetAllAsync();
        var result = users.Select(u => new { u.Id, u.Username, u.FullName });
        return Ok(ApiResponse<IEnumerable<object>>.Ok(result));
    }
}
