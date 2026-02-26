using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.API.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepo;
    private readonly ITicketRepository _ticketRepo;

    public CategoryService(ICategoryRepository categoryRepo, ITicketRepository ticketRepo)
    {
        _categoryRepo = categoryRepo;
        _ticketRepo = ticketRepo;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _categoryRepo.GetAllAsync();
        return categories.Select(MapToDto);
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(string id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        return category == null ? null : MapToDto(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedDate = DateTime.UtcNow
        };

        var created = await _categoryRepo.CreateAsync(category);
        return MapToDto(created);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(string id, UpdateCategoryDto dto)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null) return null;

        if (dto.Name != null) category.Name = dto.Name;
        if (dto.Description != null) category.Description = dto.Description;

        await _categoryRepo.UpdateAsync(category);
        return MapToDto(category);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(string id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category == null) return (false, "Category not found");

        var tickets = await _ticketRepo.GetByCategoryAsync(id);
        if (tickets.Any())
            return (false, "Cannot delete category with existing tickets");

        await _categoryRepo.DeleteAsync(id);
        return (true, null);
    }

    private static CategoryResponseDto MapToDto(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        CreatedDate = category.CreatedDate
    };
}
