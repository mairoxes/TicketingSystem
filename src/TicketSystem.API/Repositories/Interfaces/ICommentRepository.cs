using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.API.Repositories.Interfaces;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>> GetAllAsync();
    Task<Comment?> GetByIdAsync(string id);
    Task<Comment> CreateAsync(Comment entity);
    Task UpdateAsync(Comment entity);
    Task DeleteAsync(string id);
    Task<IEnumerable<Comment>> GetByTicketIdAsync(string ticketId);
}
