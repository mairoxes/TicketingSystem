using Microsoft.AspNetCore.Mvc;
using TicketSystem.BFF.Services;
using TicketSystem.Shared.Models.DTOs.Categories;

namespace TicketSystem.BFF.Controllers;

[ApiController]
[Route("bff/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ApiClient _api;

    public CategoriesController(ApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return await _api.GetAsync("api/categories");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        return await _api.GetAsync($"api/categories/{id}");
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        return await _api.PostAsync("api/categories", dto);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(string id, UpdateCategoryDto dto)
    {
        return await _api.PatchAsync($"api/categories/{id}", dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        return await _api.DeleteAsync($"api/categories/{id}");
    }
}
