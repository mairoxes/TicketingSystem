using System.Net.Http.Json;
using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Client.Services;

public class CategoryService : ICategoryService
{
    private readonly HttpClient _http;

    public CategoryService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResponse<List<CategoryResponseDto>>?> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<ApiResponse<List<CategoryResponseDto>>>("bff/categories");
    }

    public async Task<ApiResponse<CategoryResponseDto>?> GetByIdAsync(string id)
    {
        return await _http.GetFromJsonAsync<ApiResponse<CategoryResponseDto>>($"bff/categories/{id}");
    }

    public async Task<ApiResponse<CategoryResponseDto>?> CreateAsync(CreateCategoryDto dto)
    {
        var response = await _http.PostAsJsonAsync("bff/categories", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryResponseDto>>();
    }

    public async Task<ApiResponse<CategoryResponseDto>?> UpdateAsync(string id, UpdateCategoryDto dto)
    {
        var response = await _http.PatchAsJsonAsync($"bff/categories/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<CategoryResponseDto>>();
    }

    public async Task DeleteAsync(string id)
    {
        await _http.DeleteAsync($"bff/categories/{id}");
    }
}
