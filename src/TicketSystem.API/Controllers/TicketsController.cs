using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Common;
using TicketSystem.Shared.Models.DTOs.Tickets;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.API.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<TicketResponseDto>>>> GetAll(
        [FromQuery] TicketStatus? status,
        [FromQuery] string? categoryId)
    {
        var tickets = await _ticketService.GetAllAsync(status, categoryId);
        return Ok(ApiResponse<IEnumerable<TicketResponseDto>>.Ok(tickets));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TicketResponseDto>>> GetById(string id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket == null)
            return NotFound(ApiResponse<TicketResponseDto>.Fail("Ticket not found"));

        return Ok(ApiResponse<TicketResponseDto>.Ok(ticket));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TicketResponseDto>>> Create([FromBody] CreateTicketDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userName = User.FindFirstValue(ClaimTypes.Name)!;

        try
        {
            var ticket = await _ticketService.CreateAsync(dto, userId, userName);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id },
                ApiResponse<TicketResponseDto>.Ok(ticket));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<TicketResponseDto>.Fail(ex.Message));
        }
    }

    [Authorize]
    [HttpPatch("{id}")]
    public async Task<ActionResult<ApiResponse<TicketResponseDto>>> Update(string id, [FromBody] UpdateTicketDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userRole = User.FindFirstValue(ClaimTypes.Role)!;

        try
        {
            var ticket = await _ticketService.UpdateAsync(id, dto, userId, userRole);
            if (ticket == null)
                return NotFound(ApiResponse<TicketResponseDto>.Fail("Ticket not found"));

            return Ok(ApiResponse<TicketResponseDto>.Ok(ticket));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResponse<TicketResponseDto>.Fail(ex.Message));
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userRole = User.FindFirstValue(ClaimTypes.Role)!;

        try
        {
            var result = await _ticketService.DeleteAsync(id, userId, userRole);
            if (!result)
                return NotFound(ApiResponse<bool>.Fail("Ticket not found"));

            return Ok(ApiResponse<bool>.Ok(true, "Ticket deleted"));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [Authorize]
    [HttpPatch("{id}/close")]
    public async Task<ActionResult<ApiResponse<TicketResponseDto>>> Close(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userRole = User.FindFirstValue(ClaimTypes.Role)!;

        try
        {
            var ticket = await _ticketService.CloseAsync(id, userId, userRole);
            if (ticket == null)
                return NotFound(ApiResponse<TicketResponseDto>.Fail("Ticket not found"));

            return Ok(ApiResponse<TicketResponseDto>.Ok(ticket, "Ticket closed"));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
