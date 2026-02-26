using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TicketSystem.API.Controllers;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Tests.Unit.Controllers;

public class CategoriesControllerTests
{
    private readonly Mock<ICategoryService> _mockService = new();
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _controller = new CategoriesController(_mockService.Object);
    }

    [Fact]
    public async Task GetAll_Returns200WithList()
    {
        var categories = new List<CategoryResponseDto>
        {
            new() { Id = "1", Name = "Bug" },
            new() { Id = "2", Name = "Feature" }
        };
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(categories);

        var result = await _controller.GetAll();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<CategoryResponseDto>>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_Returns200()
    {
        var category = new CategoryResponseDto { Id = "1", Name = "Bug" };
        _mockService.Setup(s => s.GetByIdAsync("1")).ReturnsAsync(category);

        var result = await _controller.GetById("1");

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<CategoryResponseDto>>().Subject;
        response.Data!.Name.Should().Be("Bug");
    }

    [Fact]
    public async Task GetById_WhenNotFound_Returns404()
    {
        _mockService.Setup(s => s.GetByIdAsync("999")).ReturnsAsync((CategoryResponseDto?)null);

        var result = await _controller.GetById("999");

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Create_Returns201()
    {
        var dto = new CreateCategoryDto { Name = "Bug" };
        var response = new CategoryResponseDto { Id = "new-id", Name = "Bug" };
        _mockService.Setup(s => s.CreateAsync(dto)).ReturnsAsync(response);

        var result = await _controller.Create(dto);

        result.Result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task Update_Returns200()
    {
        var dto = new UpdateCategoryDto { Name = "Updated" };
        var response = new CategoryResponseDto { Id = "1", Name = "Updated" };
        _mockService.Setup(s => s.UpdateAsync("1", dto)).ReturnsAsync(response);

        var result = await _controller.Update("1", dto);

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Delete_Returns200()
    {
        _mockService.Setup(s => s.DeleteAsync("1")).ReturnsAsync((true, (string?)null));

        var result = await _controller.Delete("1");

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Delete_WhenCategoryInUse_Returns400()
    {
        _mockService.Setup(s => s.DeleteAsync("1"))
            .ReturnsAsync((false, "Cannot delete category with existing tickets"));

        var result = await _controller.Delete("1");

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }
}
