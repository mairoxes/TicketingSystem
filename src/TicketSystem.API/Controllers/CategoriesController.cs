using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryResponseDto>>>> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<CategoryResponseDto>>.Ok(categories));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> GetById(string id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound(ApiResponse<CategoryResponseDto>.Fail("Category not found"));

        return Ok(ApiResponse<CategoryResponseDto>.Ok(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> Create([FromBody] CreateCategoryDto dto)
    {
        var category = await _categoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = category.Id },
            ApiResponse<CategoryResponseDto>.Ok(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}")]
    public async Task<ActionResult<ApiResponse<CategoryResponseDto>>> Update(string id, [FromBody] UpdateCategoryDto dto)
    {
        var category = await _categoryService.UpdateAsync(id, dto);
        if (category == null)
            return NotFound(ApiResponse<CategoryResponseDto>.Fail("Category not found"));

        return Ok(ApiResponse<CategoryResponseDto>.Ok(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(string id)
    {
        var (success, error) = await _categoryService.DeleteAsync(id);
        if (!success)
            return BadRequest(ApiResponse<bool>.Fail(error!));

        return Ok(ApiResponse<bool>.Ok(true, "Category deleted"));
    }
}
