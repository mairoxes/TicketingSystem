using Microsoft.AspNetCore.Mvc;
using TicketSystem.BFF.Services;

namespace TicketSystem.BFF.Controllers;

[ApiController]
[Route("bff/users")]
public class UsersController : ControllerBase
{
    private readonly ApiClient _api;

    public UsersController(ApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return await _api.GetAsync("api/users");
    }
}
