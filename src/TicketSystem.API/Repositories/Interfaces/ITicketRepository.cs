using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.API.Repositories.Interfaces;

public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(string id);
    Task<Ticket> CreateAsync(Ticket entity);
    Task UpdateAsync(Ticket entity);
    Task DeleteAsync(string id);
    Task<IEnumerable<Ticket>> GetByStatusAsync(TicketStatus status);
    Task<IEnumerable<Ticket>> GetByCategoryAsync(string categoryId);
}
