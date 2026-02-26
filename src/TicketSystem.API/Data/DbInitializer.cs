using MongoDB.Bson;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.API.Data;

public class DbInitializer
{
    private readonly TicketSystemDbContext _context;

    public DbInitializer(TicketSystemDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        _context.Database.EnsureCreated();

        if (_context.Categories.Any())
            return;

        var categories = new List<Category>
        {
            new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Bug", Description = "Software defects and errors", CreatedDate = DateTime.UtcNow },
            new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Feature Request", Description = "New feature proposals", CreatedDate = DateTime.UtcNow },
            new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Support", Description = "Help and support requests", CreatedDate = DateTime.UtcNow },
            new() { Id = ObjectId.GenerateNewId().ToString(), Name = "Improvement", Description = "Enhancements to existing features", CreatedDate = DateTime.UtcNow }
        };

        _context.Categories.AddRange(categories);
        await _context.SaveChangesAsync();

        if (!_context.Users.Any())
        {
            var admin = new User
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Username = "admin",
                Email = "admin@ticketsystem.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!", 12),
                FullName = "System Administrator",
                Role = UserRole.Admin,
                CreatedDate = DateTime.UtcNow
            };

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();
        }
    }
}
