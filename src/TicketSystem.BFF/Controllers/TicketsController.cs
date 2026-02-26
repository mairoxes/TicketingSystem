using Microsoft.AspNetCore.Mvc;
using TicketSystem.BFF.Services;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.DTOs.Common;
using TicketSystem.Shared.Models.DTOs.Tickets;

namespace TicketSystem.BFF.Controllers;

[ApiController]
[Route("bff/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ApiClient _api;

    public TicketsController(ApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] string? categoryId)
    {
        var query = "api/tickets";
        var parameters = new List<string>();
        if (!string.IsNullOrEmpty(status)) parameters.Add($"status={status}");
        if (!string.IsNullOrEmpty(categoryId)) parameters.Add($"categoryId={categoryId}");
        if (parameters.Count > 0) query += "?" + string.Join("&", parameters);

        return await _api.GetAsync(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var ticketTask = _api.GetAsync<ApiResponse<TicketResponseDto>>($"api/tickets/{id}");
        var commentsTask = _api.GetAsync<ApiResponse<List<CommentResponseDto>>>($"api/tickets/{id}/comments");

        await Task.WhenAll(ticketTask, commentsTask);

        var ticketResponse = ticketTask.Result;
        var commentsResponse = commentsTask.Result;

        if (ticketResponse?.Data == null)
            return NotFound(ApiResponse<TicketDetailDto>.Fail("Ticket not found"));

        var detail = new TicketDetailDto
        {
            Ticket = ticketResponse.Data,
            Comments = commentsResponse?.Data ?? []
        };

        return Ok(ApiResponse<TicketDetailDto>.Ok(detail));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketDto dto)
    {
        return await _api.PostAsync("api/tickets", dto);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, UpdateTicketDto dto)
    {
        return await _api.PatchAsync($"api/tickets/{id}", dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        return await _api.DeleteAsync($"api/tickets/{id}");
    }

    [HttpPatch("{id}/close")]
    public async Task<IActionResult> Close(string id)
    {
        return await _api.PatchNoBodyAsync($"api/tickets/{id}/close");
    }
}
