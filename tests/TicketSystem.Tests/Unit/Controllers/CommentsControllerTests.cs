using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TicketSystem.API.Controllers;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.DTOs.Common;

namespace TicketSystem.Tests.Unit.Controllers;

public class CommentsControllerTests
{
    private readonly Mock<ICommentService> _mockService = new();
    private readonly CommentsController _controller;

    public CommentsControllerTests()
    {
        _controller = new CommentsController(_mockService.Object);
        SetupUserClaims("user1", "TestUser");
    }

    private void SetupUserClaims(string userId, string userName)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, userName),
            new(ClaimTypes.Role, "User")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    [Fact]
    public async Task GetByTicketId_Returns200WithComments()
    {
        var comments = new List<CommentResponseDto>
        {
            new() { Id = "1", TicketId = "t1", Content = "C1", AuthorName = "U" },
            new() { Id = "2", TicketId = "t1", Content = "C2", AuthorName = "U" }
        };
        _mockService.Setup(s => s.GetByTicketIdAsync("t1")).ReturnsAsync(comments);

        var result = await _controller.GetByTicketId("t1");

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<IEnumerable<CommentResponseDto>>>().Subject;
        response.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task Create_Returns201()
    {
        var dto = new CreateCommentDto { Content = "New comment" };
        var response = new CommentResponseDto
        {
            Id = "new-id", TicketId = "t1", Content = "New comment", AuthorName = "TestUser"
        };
        _mockService.Setup(s => s.CreateAsync("t1", dto, "user1", "TestUser")).ReturnsAsync(response);

        var result = await _controller.Create("t1", dto);

        result.Result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task Update_WhenAuthor_Returns200()
    {
        var dto = new UpdateCommentDto { Content = "Updated" };
        var response = new CommentResponseDto
        {
            Id = "c1", TicketId = "t1", Content = "Updated", AuthorName = "TestUser"
        };
        _mockService.Setup(s => s.UpdateAsync("c1", dto, "user1")).ReturnsAsync(response);

        var result = await _controller.Update("t1", "c1", dto);

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Update_WhenNotAuthor_ReturnsForbid()
    {
        var dto = new UpdateCommentDto { Content = "Updated" };
        _mockService.Setup(s => s.UpdateAsync("c1", dto, "user1"))
            .ThrowsAsync(new UnauthorizedAccessException());

        var result = await _controller.Update("t1", "c1", dto);

        result.Result.Should().BeOfType<ForbidResult>();
    }

    [Fact]
    public async Task Delete_WhenAuthor_Returns200()
    {
        _mockService.Setup(s => s.DeleteAsync("c1", "user1")).ReturnsAsync(true);

        var result = await _controller.Delete("t1", "c1");

        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Delete_WhenNotAuthor_ReturnsForbid()
    {
        _mockService.Setup(s => s.DeleteAsync("c1", "user1"))
            .ThrowsAsync(new UnauthorizedAccessException());

        var result = await _controller.Delete("t1", "c1");

        result.Result.Should().BeOfType<ForbidResult>();
    }
}
