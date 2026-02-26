using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace TicketSystem.BFF.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IActionResult> GetAsync(string path)
    {
        ForwardAuthHeader();
        var response = await _httpClient.GetAsync(path);
        return await ToActionResult(response);
    }

    public async Task<T?> GetAsync<T>(string path)
    {
        ForwardAuthHeader();
        var response = await _httpClient.GetAsync(path);
        if (!response.IsSuccessStatusCode) return default;
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<IActionResult> PostAsync<TRequest>(string path, TRequest data)
    {
        ForwardAuthHeader();
        var response = await _httpClient.PostAsJsonAsync(path, data);
        return await ToActionResult(response);
    }

    public async Task<IActionResult> PatchAsync<TRequest>(string path, TRequest data)
    {
        ForwardAuthHeader();
        var response = await _httpClient.PatchAsJsonAsync(path, data);
        return await ToActionResult(response);
    }

    public async Task<IActionResult> PatchNoBodyAsync(string path)
    {
        ForwardAuthHeader();
        var response = await _httpClient.PatchAsync(path, null);
        return await ToActionResult(response);
    }

    public async Task<IActionResult> DeleteAsync(string path)
    {
        ForwardAuthHeader();
        var response = await _httpClient.DeleteAsync(path);
        return await ToActionResult(response);
    }

    private static async Task<IActionResult> ToActionResult(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return new ContentResult
        {
            StatusCode = (int)response.StatusCode,
            Content = content,
            ContentType = "application/json"
        };
    }

    private void ForwardAuthHeader()
    {
        var token = _httpContextAccessor.HttpContext?
            .Request.Headers["Authorization"].FirstOrDefault();
        _httpClient.DefaultRequestHeaders.Authorization = token != null
            ? AuthenticationHeaderValue.Parse(token)
            : null;
    }
}
