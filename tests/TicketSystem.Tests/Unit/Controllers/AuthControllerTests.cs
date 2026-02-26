using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TicketSystem.API.Controllers;
using TicketSystem.API.Services.Interfaces;
using TicketSystem.Shared.Models.DTOs.Auth;
using TicketSystem.Shared.Models.DTOs.Common;
using TicketSystem.Tests.Helpers;

namespace TicketSystem.Tests.Unit.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _mockService = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(_mockService.Object);
    }

    private void SetupAuthenticatedUser(string userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, "testuser"),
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
    public async Task Register_Returns200OnSuccess()
    {
        var dto = TestDataBuilder.CreateRegisterDto();
        var authResponse = new AuthResponseDto
        {
            Token = "jwt-token",
            UserId = "new-id",
            Username = dto.Username,
            Role = "User"
        };
        _mockService.Setup(s => s.RegisterAsync(dto)).ReturnsAsync((authResponse, (string?)null));

        var result = await _controller.Register(dto);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<AuthResponseDto>>().Subject;
        response.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Register_Returns400OnDuplicate()
    {
        var dto = TestDataBuilder.CreateRegisterDto();
        _mockService.Setup(s => s.RegisterAsync(dto))
            .ReturnsAsync(((AuthResponseDto?)null, "Username already exists"));

        var result = await _controller.Register(dto);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Login_Returns200WithToken()
    {
        var dto = TestDataBuilder.CreateLoginDto();
        var authResponse = new AuthResponseDto
        {
            Token = "jwt-token",
            UserId = "user-id",
            Username = dto.Username,
            Role = "User"
        };
        _mockService.Setup(s => s.LoginAsync(dto)).ReturnsAsync(authResponse);

        var result = await _controller.Login(dto);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<AuthResponseDto>>().Subject;
        response.Data!.Token.Should().Be("jwt-token");
    }

    [Fact]
    public async Task Login_Returns401OnBadCredentials()
    {
        var dto = TestDataBuilder.CreateLoginDto();
        _mockService.Setup(s => s.LoginAsync(dto)).ReturnsAsync((AuthResponseDto?)null);

        var result = await _controller.Login(dto);

        result.Result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task GetMe_WhenAuthenticated_ReturnsUserInfo()
    {
        SetupAuthenticatedUser("user1");
        var authResponse = new AuthResponseDto
        {
            Token = "jwt-token",
            UserId = "user1",
            Username = "testuser",
            Role = "User"
        };
        _mockService.Setup(s => s.GetCurrentUserAsync("user1")).ReturnsAsync(authResponse);

        var result = await _controller.GetCurrentUser();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<AuthResponseDto>>().Subject;
        response.Data!.UserId.Should().Be("user1");
    }
}
