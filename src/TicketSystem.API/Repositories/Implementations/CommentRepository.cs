using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using TicketSystem.API.Data;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.API.Repositories.Implementations;

public class CommentRepository : ICommentRepository
{
    private readonly TicketSystemDbContext _context;

    public CommentRepository(TicketSystemDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Comment>> GetAllAsync()
    {
        return await _context.Comments.ToListAsync();
    }

    public async Task<Comment?> GetByIdAsync(string id)
    {
        return await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Comment> CreateAsync(Comment entity)
    {
        if (string.IsNullOrEmpty(entity.Id))
            entity.Id = ObjectId.GenerateNewId().ToString();
        _context.Comments.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Comment entity)
    {
        _context.Comments.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id)
    {
        var comment = await GetByIdAsync(id);
        if (comment != null)
        {
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Comment>> GetByTicketIdAsync(string ticketId)
    {
        return await _context.Comments
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedDate)
            .ToListAsync();
    }
}
