using TicketSystem.Shared.Models.DTOs.Comments;

namespace TicketSystem.API.Services.Interfaces;

public interface ICommentService
{
    Task<IEnumerable<CommentResponseDto>> GetByTicketIdAsync(string ticketId);
    Task<CommentResponseDto?> CreateAsync(string ticketId, CreateCommentDto dto, string userId, string userName);
    Task<CommentResponseDto?> UpdateAsync(string commentId, UpdateCommentDto dto, string userId);
    Task<bool> DeleteAsync(string commentId, string userId);
}
