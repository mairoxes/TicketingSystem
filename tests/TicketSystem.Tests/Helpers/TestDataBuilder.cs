using MongoDB.Bson;
using TicketSystem.Shared.Models.DTOs.Auth;
using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.DTOs.Tickets;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.Tests.Helpers;

public static class TestDataBuilder
{
    public static Ticket CreateTicket(
        string? id = null,
        string? title = null,
        string? authorId = null,
        string? authorName = null,
        TicketStatus? status = null,
        string? categoryId = null,
        string? categoryName = null)
    {
        return new Ticket
        {
            Id = id ?? ObjectId.GenerateNewId().ToString(),
            Title = title ?? "Test Ticket",
            Description = "Test ticket description",
            AuthorId = authorId ?? ObjectId.GenerateNewId().ToString(),
            AuthorName = authorName ?? "Test User",
            CreatedDate = DateTime.UtcNow,
            CategoryId = categoryId ?? ObjectId.GenerateNewId().ToString(),
            CategoryName = categoryName ?? "Bug",
            Priority = TicketPriority.Medium,
            Status = status ?? TicketStatus.Open
        };
    }

    public static Category CreateCategory(
        string? id = null,
        string? name = null)
    {
        return new Category
        {
            Id = id ?? ObjectId.GenerateNewId().ToString(),
            Name = name ?? "Test Category",
            Description = "Test category description",
            CreatedDate = DateTime.UtcNow
        };
    }

    public static Comment CreateComment(
        string? id = null,
        string? ticketId = null,
        string? authorId = null,
        string? authorName = null,
        string? content = null)
    {
        return new Comment
        {
            Id = id ?? ObjectId.GenerateNewId().ToString(),
            TicketId = ticketId ?? ObjectId.GenerateNewId().ToString(),
            AuthorId = authorId ?? ObjectId.GenerateNewId().ToString(),
            AuthorName = authorName ?? "Test User",
            Content = content ?? "Test comment content",
            CreatedDate = DateTime.UtcNow
        };
    }

    public static User CreateUser(
        string? id = null,
        string? username = null,
        UserRole? role = null)
    {
        return new User
        {
            Id = id ?? ObjectId.GenerateNewId().ToString(),
            Username = username ?? "testuser",
            Email = $"{username ?? "testuser"}@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("TestPass123!", 12),
            FullName = "Test User",
            Role = role ?? UserRole.User,
            CreatedDate = DateTime.UtcNow
        };
    }

    public static CreateTicketDto CreateTicketDto(
        string? title = null,
        string? categoryId = null)
    {
        return new CreateTicketDto
        {
            Title = title ?? "New Ticket",
            Description = "New ticket description",
            CategoryId = categoryId ?? ObjectId.GenerateNewId().ToString(),
            Priority = TicketPriority.Medium
        };
    }

    public static LoginDto CreateLoginDto(
        string? username = null,
        string? password = null)
    {
        return new LoginDto
        {
            Username = username ?? "testuser",
            Password = password ?? "TestPass123!"
        };
    }

    public static RegisterDto CreateRegisterDto(
        string? username = null)
    {
        var name = username ?? $"testuser_{Guid.NewGuid():N}";
        return new RegisterDto
        {
            Username = name,
            Email = $"{name}@test.com",
            Password = "TestPass123!",
            FullName = "Test User"
        };
    }
}
