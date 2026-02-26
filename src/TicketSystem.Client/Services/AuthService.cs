using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using TicketSystem.Shared.Models.DTOs.Auth;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Client.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthService(
        HttpClient http,
        ILocalStorageService localStorage,
        AuthenticationStateProvider authStateProvider)
    {
        _http = http;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<ApiResponse<AuthResponseDto>?> LoginAsync(LoginDto dto)
    {
        var response = await _http.PostAsJsonAsync("bff/auth/login", dto);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();

        if (result is { Success: true, Data: not null })
        {
            await _localStorage.SetItemAsStringAsync("authToken", result.Data.Token);
            ((CustomAuthStateProvider)_authStateProvider).NotifyAuthStateChanged();
        }

        return result;
    }

    public async Task<ApiResponse<AuthResponseDto>?> RegisterAsync(RegisterDto dto)
    {
        var response = await _http.PostAsJsonAsync("bff/auth/register", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        ((CustomAuthStateProvider)_authStateProvider).NotifyAuthStateChanged();
    }
}
