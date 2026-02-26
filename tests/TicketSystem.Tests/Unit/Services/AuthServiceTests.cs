using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Implementations;
using TicketSystem.Shared.Models.DTOs.Auth;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;
using TicketSystem.Tests.Helpers;

namespace TicketSystem.Tests.Unit.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly IConfiguration _config;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        var configData = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
            ["Jwt:Issuer"] = "TicketSystem.API",
            ["Jwt:Audience"] = "TicketSystem.Client",
            ["Jwt:ExpirationInMinutes"] = "60"
        };
        _config = new ConfigurationBuilder().AddInMemoryCollection(configData).Build();
        _service = new AuthService(_userRepo.Object, _config);
    }

    [Fact]
    public async Task Register_WithValidData_CreatesUser()
    {
        var dto = TestDataBuilder.CreateRegisterDto();
        _userRepo.Setup(r => r.GetByUsernameAsync(dto.Username)).ReturnsAsync((User?)null);
        _userRepo.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync((User?)null);
        _userRepo.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = "generated-id"; return u; });

        var (response, error) = await _service.RegisterAsync(dto);

        response.Should().NotBeNull();
        error.Should().BeNull();
        response!.Username.Should().Be(dto.Username);
        _userRepo.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task Register_HashesPassword()
    {
        var dto = TestDataBuilder.CreateRegisterDto();
        _userRepo.Setup(r => r.GetByUsernameAsync(dto.Username)).ReturnsAsync((User?)null);
        _userRepo.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync((User?)null);

        User? capturedUser = null;
        _userRepo.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u)
            .ReturnsAsync((User u) => { u.Id = "generated-id"; return u; });

        await _service.RegisterAsync(dto);

        capturedUser.Should().NotBeNull();
        capturedUser!.PasswordHash.Should().NotBe(dto.Password);
        BCrypt.Net.BCrypt.Verify(dto.Password, capturedUser.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task Register_WhenUsernameExists_ReturnsError()
    {
        var dto = TestDataBuilder.CreateRegisterDto();
        var existingUser = TestDataBuilder.CreateUser(username: dto.Username);
        _userRepo.Setup(r => r.GetByUsernameAsync(dto.Username)).ReturnsAsync(existingUser);

        var (response, error) = await _service.RegisterAsync(dto);

        response.Should().BeNull();
        error.Should().Contain("Username already exists");
    }

    [Fact]
    public async Task Register_WhenEmailExists_ReturnsError()
    {
        var dto = TestDataBuilder.CreateRegisterDto();
        _userRepo.Setup(r => r.GetByUsernameAsync(dto.Username)).ReturnsAsync((User?)null);
        var existingUser = TestDataBuilder.CreateUser();
        _userRepo.Setup(r => r.GetByEmailAsync(dto.Email)).ReturnsAsync(existingUser);

        var (response, error) = await _service.RegisterAsync(dto);

        response.Should().BeNull();
        error.Should().Contain("Email already exists");
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var password = "TestPass123!";
        var user = TestDataBuilder.CreateUser(username: "testuser");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, 12);
        _userRepo.Setup(r => r.GetByUsernameAsync("testuser")).ReturnsAsync(user);

        var dto = new LoginDto { Username = "testuser", Password = password };
        var result = await _service.LoginAsync(dto);

        result.Should().NotBeNull();
        result!.Token.Should().NotBeNullOrEmpty();
        result.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task Login_WithInvalidUsername_ReturnsNull()
    {
        _userRepo.Setup(r => r.GetByUsernameAsync("unknown")).ReturnsAsync((User?)null);

        var dto = new LoginDto { Username = "unknown", Password = "any" };
        var result = await _service.LoginAsync(dto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsNull()
    {
        var user = TestDataBuilder.CreateUser();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct", 12);
        _userRepo.Setup(r => r.GetByUsernameAsync(user.Username)).ReturnsAsync(user);

        var dto = new LoginDto { Username = user.Username, Password = "wrong" };
        var result = await _service.LoginAsync(dto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Login_TokenContainsCorrectClaims()
    {
        var password = "TestPass123!";
        var user = TestDataBuilder.CreateUser(username: "admin", role: UserRole.Admin);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, 12);
        _userRepo.Setup(r => r.GetByUsernameAsync("admin")).ReturnsAsync(user);

        var dto = new LoginDto { Username = "admin", Password = password };
        var result = await _service.LoginAsync(dto);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(result!.Token);

        token.Claims.Should().Contain(c => c.Type == ClaimTypes.NameIdentifier && c.Value == user.Id);
        token.Claims.Should().Contain(c => c.Type == ClaimTypes.Name && c.Value == "admin");
        token.Claims.Should().Contain(c => c.Type == ClaimTypes.Role && c.Value == "Admin");
    }
}
