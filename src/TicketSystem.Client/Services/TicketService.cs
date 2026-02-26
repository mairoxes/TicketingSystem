using System.Net.Http.Json;
using TicketSystem.Shared.Models.DTOs.Common;
using TicketSystem.Shared.Models.DTOs.Tickets;

namespace TicketSystem.Client.Services;

public class TicketService : ITicketService
{
    private readonly HttpClient _http;

    public TicketService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResponse<List<TicketResponseDto>>?> GetAllAsync(string? status = null, string? categoryId = null)
    {
        var query = "bff/tickets";
        var parameters = new List<string>();
        if (!string.IsNullOrEmpty(status)) parameters.Add($"status={status}");
        if (!string.IsNullOrEmpty(categoryId)) parameters.Add($"categoryId={categoryId}");
        if (parameters.Count > 0) query += "?" + string.Join("&", parameters);

        return await _http.GetFromJsonAsync<ApiResponse<List<TicketResponseDto>>>(query);
    }

    public async Task<ApiResponse<TicketDetailDto>?> GetByIdAsync(string id)
    {
        return await _http.GetFromJsonAsync<ApiResponse<TicketDetailDto>>($"bff/tickets/{id}");
    }

    public async Task<ApiResponse<TicketResponseDto>?> CreateAsync(CreateTicketDto dto)
    {
        var response = await _http.PostAsJsonAsync("bff/tickets", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TicketResponseDto>>();
    }

    public async Task<ApiResponse<TicketResponseDto>?> UpdateAsync(string id, UpdateTicketDto dto)
    {
        var response = await _http.PatchAsJsonAsync($"bff/tickets/{id}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TicketResponseDto>>();
    }

    public async Task DeleteAsync(string id)
    {
        await _http.DeleteAsync($"bff/tickets/{id}");
    }

    public async Task CloseAsync(string id)
    {
        await _http.PatchAsync($"bff/tickets/{id}/close", null);
    }
}
