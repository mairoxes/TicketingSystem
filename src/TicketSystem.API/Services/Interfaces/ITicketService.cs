using TicketSystem.Shared.Models.DTOs.Tickets;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.API.Services.Interfaces;

public interface ITicketService
{
    Task<IEnumerable<TicketResponseDto>> GetAllAsync(TicketStatus? status = null, string? categoryId = null);
    Task<TicketResponseDto?> GetByIdAsync(string id);
    Task<TicketResponseDto> CreateAsync(CreateTicketDto dto, string userId, string userName);
    Task<TicketResponseDto?> UpdateAsync(string id, UpdateTicketDto dto, string userId, string userRole);
    Task<bool> DeleteAsync(string id, string userId, string userRole);
    Task<TicketResponseDto?> CloseAsync(string id, string userId, string userRole);
}
