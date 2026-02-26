using Microsoft.AspNetCore.Mvc;
using TicketSystem.BFF.Services;
using TicketSystem.Shared.Models.DTOs.Comments;

namespace TicketSystem.BFF.Controllers;

[ApiController]
[Route("bff/tickets/{ticketId}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ApiClient _api;

    public CommentsController(ApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> GetByTicketId(string ticketId)
    {
        return await _api.GetAsync($"api/tickets/{ticketId}/comments");
    }

    [HttpPost]
    public async Task<IActionResult> Create(string ticketId, CreateCommentDto dto)
    {
        return await _api.PostAsync($"api/tickets/{ticketId}/comments", dto);
    }

    [HttpPatch("{commentId}")]
    public async Task<IActionResult> Update(string ticketId, string commentId, UpdateCommentDto dto)
    {
        return await _api.PatchAsync($"api/tickets/{ticketId}/comments/{commentId}", dto);
    }

    [HttpDelete("{commentId}")]
    public async Task<IActionResult> Delete(string ticketId, string commentId)
    {
        return await _api.DeleteAsync($"api/tickets/{ticketId}/comments/{commentId}");
    }
}
