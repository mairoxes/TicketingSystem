using TicketSystem.Shared.Models.DTOs.Categories;

namespace TicketSystem.API.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryResponseDto>> GetAllAsync();
    Task<CategoryResponseDto?> GetByIdAsync(string id);
    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto);
    Task<CategoryResponseDto?> UpdateAsync(string id, UpdateCategoryDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(string id);
}
