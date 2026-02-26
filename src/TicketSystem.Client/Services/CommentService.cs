using System.Net.Http.Json;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Client.Services;

public class CommentService : ICommentService
{
    private readonly HttpClient _http;

    public CommentService(HttpClient http)
    {
        _http = http;
    }

    public async Task<ApiResponse<List<CommentResponseDto>>?> GetByTicketIdAsync(string ticketId)
    {
        return await _http.GetFromJsonAsync<ApiResponse<List<CommentResponseDto>>>(
            $"bff/tickets/{ticketId}/comments");
    }

    public async Task<ApiResponse<CommentResponseDto>?> CreateAsync(string ticketId, CreateCommentDto dto)
    {
        var response = await _http.PostAsJsonAsync($"bff/tickets/{ticketId}/comments", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<CommentResponseDto>>();
    }

    public async Task<ApiResponse<CommentResponseDto>?> UpdateAsync(string ticketId, string commentId, UpdateCommentDto dto)
    {
        var response = await _http.PatchAsJsonAsync($"bff/tickets/{ticketId}/comments/{commentId}", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<CommentResponseDto>>();
    }

    public async Task DeleteAsync(string ticketId, string commentId)
    {
        await _http.DeleteAsync($"bff/tickets/{ticketId}/comments/{commentId}");
    }
}
