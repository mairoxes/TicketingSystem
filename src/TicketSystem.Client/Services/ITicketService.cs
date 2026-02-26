using TicketSystem.Shared.Models.DTOs.Common;
using TicketSystem.Shared.Models.DTOs.Tickets;

namespace TicketSystem.Client.Services;

public interface ITicketService
{
    Task<ApiResponse<List<TicketResponseDto>>?> GetAllAsync(string? status = null, string? categoryId = null);
    Task<ApiResponse<TicketDetailDto>?> GetByIdAsync(string id);
    Task<ApiResponse<TicketResponseDto>?> CreateAsync(CreateTicketDto dto);
    Task<ApiResponse<TicketResponseDto>?> UpdateAsync(string id, UpdateTicketDto dto);
    Task DeleteAsync(string id);
    Task CloseAsync(string id);
}
