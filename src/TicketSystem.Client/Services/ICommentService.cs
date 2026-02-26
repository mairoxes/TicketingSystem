using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Client.Services;

public interface ICommentService
{
    Task<ApiResponse<List<CommentResponseDto>>?> GetByTicketIdAsync(string ticketId);
    Task<ApiResponse<CommentResponseDto>?> CreateAsync(string ticketId, CreateCommentDto dto);
    Task<ApiResponse<CommentResponseDto>?> UpdateAsync(string ticketId, string commentId, UpdateCommentDto dto);
    Task DeleteAsync(string ticketId, string commentId);
}
