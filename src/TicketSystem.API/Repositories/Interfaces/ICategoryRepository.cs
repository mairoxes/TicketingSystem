using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.API.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(string id);
    Task<Category> CreateAsync(Category entity);
    Task UpdateAsync(Category entity);
    Task DeleteAsync(string id);
}
