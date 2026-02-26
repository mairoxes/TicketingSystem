using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Client.Services;

public interface ICategoryService
{
    Task<ApiResponse<List<CategoryResponseDto>>?> GetAllAsync();
    Task<ApiResponse<CategoryResponseDto>?> GetByIdAsync(string id);
    Task<ApiResponse<CategoryResponseDto>?> CreateAsync(CreateCategoryDto dto);
    Task<ApiResponse<CategoryResponseDto>?> UpdateAsync(string id, UpdateCategoryDto dto);
    Task DeleteAsync(string id);
}
