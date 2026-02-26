using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TicketSystem.API.Controllers;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Common;
using TicketSystem.Shared.Models.DTOs.Tickets;
using TicketSystem.Shared.Models.Enums;
using TicketSystem.Tests.Helpers;

namespace TicketSystem.Tests.Unit.Controllers;

public class TicketsControllerTests
{
    private readonly Mock<ITicketService> _mockService = new();
    private readonly TicketsController _controller;

    public TicketsControllerTests()
    {
        _controller = new TicketsController(_mockService.Object);
        SetupUserClaims("user1", "TestUser", "User");
    }

    private void SetupUserClaims(string userId, string userName, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, userName),
            new(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    [Fact]
    public async Task GetAll_Returns200WithList()
    {
        var tickets = new List<TicketResponseDto>
        {
            new() { Id = "1", Title = "T1", AuthorName = "U", CategoryName = "C" },
            new() { Id = "2", Title = "T2", AuthorName = "U", CategoryName = "C" }
        };
        _mockService.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(tickets);

        var result = await _controller.GetAll(null, null);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<TicketResponseDto>>>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetById_WhenExists_Returns200WithTicket()
    {
        var ticket = new TicketResponseDto { Id = "1", Title = "Test", AuthorName = "U", CategoryName = "C" };
        _mockService.Setup(s => s.GetByIdAsync("1")).ReturnsAsync(ticket);

        var result = await _controller.GetById("1");

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<TicketResponseDto>>().Subject;
        response.Data!.Title.Should().Be("Test");
    }

    [Fact]
    public async Task GetById_WhenNotFound_Returns404()
    {
        _mockService.Setup(s => s.GetByIdAsync("999")).ReturnsAsync((TicketResponseDto?)null);

        var result = await _controller.GetById("999");

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Create_WithValidData_Returns201()
    {
        var dto = TestDataBuilder.CreateTicketDto();
        var response = new TicketResponseDto
        {
            Id = "new-id", Title = dto.Title, AuthorName = "TestUser", CategoryName = "Bug"
        };
        _mockService.Setup(s => s.CreateAsync(dto, "user1", "TestUser")).ReturnsAsync(response);

        var result = await _controller.Create(dto);

        result.Result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task Create_WhenCategoryNotFound_Returns400()
    {
        var dto = TestDataBuilder.CreateTicketDto();
        _mockService.Setup(s => s.CreateAsync(dto, "user1", "TestUser"))
            .ThrowsAsync(new ArgumentException("Category not found"));

        var result = await _controller.Create(dto);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Update_WhenExists_Returns200()
    {
        var updateDto = new UpdateTicketDto { Title = "Updated" };
        var response = new TicketResponseDto
        {
            Id = "1", Title = "Updated", AuthorName = "U", CategoryName = "C"
        };
        _mockService.Setup(s => s.UpdateAsync("1", updateDto, "user1", "User")).ReturnsAsync(response);

        var result = await _controller.Update("1", updateDto);

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Update_WhenNotFound_Returns404()
    {
        var updateDto = new UpdateTicketDto { Title = "Updated" };
        _mockService.Setup(s => s.UpdateAsync("999", updateDto, "user1", "User"))
            .ReturnsAsync((TicketResponseDto?)null);

        var result = await _controller.Update("999", updateDto);

        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Delete_WhenExists_Returns200()
    {
        _mockService.Setup(s => s.DeleteAsync("1", "user1", "User")).ReturnsAsync(true);

        var result = await _controller.Delete("1");

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Close_WhenExists_Returns200()
    {
        var response = new TicketResponseDto
        {
            Id = "1", Title = "T", Status = TicketStatus.Closed, AuthorName = "U", CategoryName = "C"
        };
        _mockService.Setup(s => s.CloseAsync("1", "user1", "User")).ReturnsAsync(response);

        var result = await _controller.Close("1");

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var apiResponse = okResult.Value.Should().BeOfType<ApiResponse<TicketResponseDto>>().Subject;
        apiResponse.Data!.Status.Should().Be(TicketStatus.Closed);
    }
}
