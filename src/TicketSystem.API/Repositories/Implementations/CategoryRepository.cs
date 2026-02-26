using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using TicketSystem.API.Data;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.API.Repositories.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly TicketSystemDbContext _context;

    public CategoryRepository(TicketSystemDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(string id)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> CreateAsync(Category entity)
    {
        if (string.IsNullOrEmpty(entity.Id))
            entity.Id = ObjectId.GenerateNewId().ToString();
        _context.Categories.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Category entity)
    {
        _context.Categories.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var category = await GetByIdAsync(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
