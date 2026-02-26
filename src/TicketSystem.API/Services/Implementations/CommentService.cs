using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.API.Services.Implementations;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepo;
    private readonly ITicketRepository _ticketRepo;

    public CommentService(ICommentRepository commentRepo, ITicketRepository ticketRepo)
    {
        _commentRepo = commentRepo;
        _ticketRepo = ticketRepo;
    }

    public async Task<IEnumerable<CommentResponseDto>> GetByTicketIdAsync(string ticketId)
    {
        var comments = await _commentRepo.GetByTicketIdAsync(ticketId);
        return comments.Select(MapToDto);
    }

    public async Task<CommentResponseDto?> CreateAsync(string ticketId, CreateCommentDto dto, string userId, string userName)
    {
        var ticket = await _ticketRepo.GetByIdAsync(ticketId);
        if (ticket == null) return null;

        var comment = new Comment
        {
            TicketId = ticketId,
            AuthorId = userId,
            AuthorName = userName,
            Content = dto.Content,
            CreatedDate = DateTime.UtcNow
        };

        var created = await _commentRepo.CreateAsync(comment);
        return MapToDto(created);
    }

    public async Task<CommentResponseDto?> UpdateAsync(string commentId, UpdateCommentDto dto, string userId)
    {
        var comment = await _commentRepo.GetByIdAsync(commentId);
        if (comment == null) return null;

        if (comment.AuthorId != userId)
            throw new UnauthorizedAccessException("Only the author can edit this comment");

        comment.Content = dto.Content;
        comment.UpdatedDate = DateTime.UtcNow;
        await _commentRepo.UpdateAsync(comment);
        return MapToDto(comment);
    }

    public async Task<bool> DeleteAsync(string commentId, string userId)
    {
        var comment = await _commentRepo.GetByIdAsync(commentId);
        if (comment == null) return false;

        if (comment.AuthorId != userId)
            throw new UnauthorizedAccessException("Only the author can delete this comment");

        await _commentRepo.DeleteAsync(commentId);
        return true;
    }

    private static CommentResponseDto MapToDto(Comment comment) => new()
    {
        Id = comment.Id,
        TicketId = comment.TicketId,
        AuthorId = comment.AuthorId,
        AuthorName = comment.AuthorName,
        Content = comment.Content,
        CreatedDate = comment.CreatedDate,
        UpdatedDate = comment.UpdatedDate
    };
}
