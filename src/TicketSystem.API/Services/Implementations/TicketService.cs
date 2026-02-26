using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Tickets;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.API.Services.Implementations;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IUserRepository _userRepo;

    public TicketService(ITicketRepository ticketRepo, ICategoryRepository categoryRepo, IUserRepository userRepo)
    {
        _ticketRepo = ticketRepo;
        _categoryRepo = categoryRepo;
        _userRepo = userRepo;
    }

    public async Task<IEnumerable<TicketResponseDto>> GetAllAsync(TicketStatus? status = null, string? categoryId = null)
    {
        IEnumerable<Ticket> tickets;

        if (status.HasValue)
            tickets = await _ticketRepo.GetByStatusAsync(status.Value);
        else if (!string.IsNullOrEmpty(categoryId))
            tickets = await _ticketRepo.GetByCategoryAsync(categoryId);
        else
            tickets = await _ticketRepo.GetAllAsync();

        return tickets.Select(MapToDto);
    }

    public async Task<TicketResponseDto?> GetByIdAsync(string id)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        return ticket == null ? null : MapToDto(ticket);
    }

    public async Task<TicketResponseDto> CreateAsync(CreateTicketDto dto, string userId, string userName)
    {
        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
        if (category == null)
            throw new ArgumentException("Category not found");

        string? assignedToName = null;
        if (!string.IsNullOrEmpty(dto.AssignedToId))
        {
            var assignee = await _userRepo.GetByIdAsync(dto.AssignedToId);
            assignedToName = assignee?.FullName;
        }

        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            AuthorId = userId,
            AuthorName = userName,
            CategoryId = dto.CategoryId,
            CategoryName = category.Name,
            Priority = dto.Priority,
            AssignedToId = dto.AssignedToId,
            AssignedToName = assignedToName,
            Status = TicketStatus.Open,
            CreatedDate = DateTime.UtcNow
        };

        var created = await _ticketRepo.CreateAsync(ticket);
        return MapToDto(created);
    }

    public async Task<TicketResponseDto?> UpdateAsync(string id, UpdateTicketDto dto, string userId, string userRole)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return null;

        if (ticket.AuthorId != userId && userRole != "Admin")
            throw new UnauthorizedAccessException("Not authorized to update this ticket");

        if (dto.Title != null) ticket.Title = dto.Title;
        if (dto.Description != null) ticket.Description = dto.Description;
        if (dto.Priority.HasValue) ticket.Priority = dto.Priority.Value;
        if (dto.Status.HasValue) ticket.Status = dto.Status.Value;

        if (dto.CategoryId != null && dto.CategoryId != ticket.CategoryId)
        {
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null) throw new ArgumentException("Category not found");
            ticket.CategoryId = dto.CategoryId;
            ticket.CategoryName = category.Name;
        }

        if (dto.AssignedToId != null)
        {
            if (string.IsNullOrEmpty(dto.AssignedToId))
            {
                ticket.AssignedToId = null;
                ticket.AssignedToName = null;
            }
            else
            {
                var assignee = await _userRepo.GetByIdAsync(dto.AssignedToId);
                ticket.AssignedToId = dto.AssignedToId;
                ticket.AssignedToName = assignee?.FullName;
            }
        }

        ticket.UpdatedDate = DateTime.UtcNow;
        await _ticketRepo.UpdateAsync(ticket);
        return MapToDto(ticket);
    }

    public async Task<bool> DeleteAsync(string id, string userId, string userRole)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return false;

        if (ticket.AuthorId != userId && userRole != "Admin")
            throw new UnauthorizedAccessException("Not authorized to delete this ticket");

        await _ticketRepo.DeleteAsync(id);
        return true;
    }

    public async Task<TicketResponseDto?> CloseAsync(string id, string userId, string userRole)
    {
        var ticket = await _ticketRepo.GetByIdAsync(id);
        if (ticket == null) return null;

        if (ticket.AuthorId != userId && userRole != "Admin")
            throw new UnauthorizedAccessException("Not authorized to close this ticket");

        ticket.Status = TicketStatus.Closed;
        ticket.UpdatedDate = DateTime.UtcNow;
        await _ticketRepo.UpdateAsync(ticket);
        return MapToDto(ticket);
    }

    private static TicketResponseDto MapToDto(Ticket ticket) => new()
    {
        Id = ticket.Id,
        Title = ticket.Title,
        Description = ticket.Description,
        AuthorId = ticket.AuthorId,
        AuthorName = ticket.AuthorName,
        CreatedDate = ticket.CreatedDate,
        UpdatedDate = ticket.UpdatedDate,
        CategoryId = ticket.CategoryId,
        CategoryName = ticket.CategoryName,
        Priority = ticket.Priority,
        AssignedToId = ticket.AssignedToId,
        AssignedToName = ticket.AssignedToName,
        Status = ticket.Status
    };
}
