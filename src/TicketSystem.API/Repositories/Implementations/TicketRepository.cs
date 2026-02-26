using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using TicketSystem.API.Data;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.API.Repositories.Implementations;

public class TicketRepository : ITicketRepository
{
    private readonly TicketSystemDbContext _context;

    public TicketRepository(TicketSystemDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        return await _context.Tickets.ToListAsync();
    }

    public async Task<Ticket?> GetByIdAsync(string id)
    {
        return await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket> CreateAsync(Ticket entity)
    {
        if (string.IsNullOrEmpty(entity.Id))
            entity.Id = ObjectId.GenerateNewId().ToString();
        _context.Tickets.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Ticket entity)
    {
        _context.Tickets.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var ticket = await GetByIdAsync(id);
        if (ticket != null)
        {
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Ticket>> GetByStatusAsync(TicketStatus status)
    {
        return await _context.Tickets.Where(t => t.Status == status).ToListAsync();
    }

    public async Task<IEnumerable<Ticket>> GetByCategoryAsync(string categoryId)
    {
        return await _context.Tickets.Where(t => t.CategoryId == categoryId).ToListAsync();
    }
}
