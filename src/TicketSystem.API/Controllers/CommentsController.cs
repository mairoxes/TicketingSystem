using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId}/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CommentResponseDto>>>> GetByTicketId(string ticketId)
    {
        var comments = await _commentService.GetByTicketIdAsync(ticketId);
        return Ok(ApiResponse<IEnumerable<CommentResponseDto>>.Ok(comments));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CommentResponseDto>>> Create(
        string ticketId, [FromBody] CreateCommentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var userName = User.FindFirstValue(ClaimTypes.Name)!;

        var comment = await _commentService.CreateAsync(ticketId, dto, userId, userName);
        if (comment == null)
            return NotFound(ApiResponse<CommentResponseDto>.Fail("Ticket not found"));

        return CreatedAtAction(nameof(GetByTicketId), new { ticketId },
            ApiResponse<CommentResponseDto>.Ok(comment));
    }

    [Authorize]
    [HttpPatch("{commentId}")]
    public async Task<ActionResult<ApiResponse<CommentResponseDto>>> Update(
        string ticketId, string commentId, [FromBody] UpdateCommentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        try
        {
            var comment = await _commentService.UpdateAsync(commentId, dto, userId);
            if (comment == null)
                return NotFound(ApiResponse<CommentResponseDto>.Fail("Comment not found"));

            return Ok(ApiResponse<CommentResponseDto>.Ok(comment));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [Authorize]
    [HttpDelete("{commentId}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(string ticketId, string commentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        try
        {
            var result = await _commentService.DeleteAsync(commentId, userId);
            if (!result)
                return NotFound(ApiResponse<bool>.Fail("Comment not found"));

            return Ok(ApiResponse<bool>.Ok(true, "Comment deleted"));
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
