using FluentAssertions;
using Moq;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Implementations;
using TicketSystem.Shared.Models.DTOs.Tickets;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Shared.Models.Enums;
using TicketSystem.Tests.Helpers;

namespace TicketSystem.Tests.Unit.Services;

public class TicketServiceTests
{
    private readonly Mock<ITicketRepository> _ticketRepo = new();
    private readonly Mock<ICategoryRepository> _categoryRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly TicketService _service;

    public TicketServiceTests()
    {
        _service = new TicketService(_ticketRepo.Object, _categoryRepo.Object, _userRepo.Object);
    }

    [Fact]
    public async Task CreateTicket_WithValidData_ReturnsCreatedTicket()
    {
        var category = TestDataBuilder.CreateCategory();
        var dto = TestDataBuilder.CreateTicketDto(categoryId: category.Id);
        _categoryRepo.Setup(r => r.GetByIdAsync(dto.CategoryId)).ReturnsAsync(category);
        _ticketRepo.Setup(r => r.CreateAsync(It.IsAny<Ticket>()))
            .ReturnsAsync((Ticket t) => { t.Id = "generated-id"; return t; });

        var result = await _service.CreateAsync(dto, "user1", "Test User");

        result.Should().NotBeNull();
        result.Title.Should().Be(dto.Title);
        result.Description.Should().Be(dto.Description);
        result.AuthorId.Should().Be("user1");
        result.AuthorName.Should().Be("Test User");
    }

    [Fact]
    public async Task CreateTicket_SetsCreatedDateToUtcNow()
    {
        var category = TestDataBuilder.CreateCategory();
        var dto = TestDataBuilder.CreateTicketDto(categoryId: category.Id);
        _categoryRepo.Setup(r => r.GetByIdAsync(dto.CategoryId)).ReturnsAsync(category);
        _ticketRepo.Setup(r => r.CreateAsync(It.IsAny<Ticket>()))
            .ReturnsAsync((Ticket t) => t);

        var before = DateTime.UtcNow;
        var result = await _service.CreateAsync(dto, "user1", "Test User");
        var after = DateTime.UtcNow;

        result.CreatedDate.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public async Task CreateTicket_SetsStatusToOpen()
    {
        var category = TestDataBuilder.CreateCategory();
        var dto = TestDataBuilder.CreateTicketDto(categoryId: category.Id);
        _categoryRepo.Setup(r => r.GetByIdAsync(dto.CategoryId)).ReturnsAsync(category);
        _ticketRepo.Setup(r => r.CreateAsync(It.IsAny<Ticket>()))
            .ReturnsAsync((Ticket t) => t);

        var result = await _service.CreateAsync(dto, "user1", "Test User");

        result.Status.Should().Be(TicketStatus.Open);
    }

    [Fact]
    public async Task CreateTicket_WhenCategoryNotFound_ThrowsException()
    {
        var dto = TestDataBuilder.CreateTicketDto();
        _categoryRepo.Setup(r => r.GetByIdAsync(dto.CategoryId)).ReturnsAsync((Category?)null);

        var act = () => _service.CreateAsync(dto, "user1", "Test User");

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*Category not found*");
    }

    [Fact]
    public async Task CreateTicket_DenormalizesCategoryName()
    {
        var category = TestDataBuilder.CreateCategory(name: "Feature Request");
        var dto = TestDataBuilder.CreateTicketDto(categoryId: category.Id);
        _categoryRepo.Setup(r => r.GetByIdAsync(dto.CategoryId)).ReturnsAsync(category);
        _ticketRepo.Setup(r => r.CreateAsync(It.IsAny<Ticket>()))
            .ReturnsAsync((Ticket t) => t);

        var result = await _service.CreateAsync(dto, "user1", "Test User");

        result.CategoryName.Should().Be("Feature Request");
    }

    [Fact]
    public async Task UpdateTicket_WithValidData_UpdatesFields()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "user1");
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        var updateDto = new UpdateTicketDto { Title = "Updated Title", Description = "Updated Desc" };

        var result = await _service.UpdateAsync(ticket.Id, updateDto, "user1", "User");

        result.Should().NotBeNull();
        result!.Title.Should().Be("Updated Title");
        result.Description.Should().Be("Updated Desc");
    }

    [Fact]
    public async Task UpdateTicket_SetsUpdatedDate()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "user1");
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        var updateDto = new UpdateTicketDto { Title = "Updated" };

        var before = DateTime.UtcNow;
        var result = await _service.UpdateAsync(ticket.Id, updateDto, "user1", "User");
        var after = DateTime.UtcNow;

        result!.UpdatedDate.Should().NotBeNull();
        result.UpdatedDate!.Value.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public async Task UpdateTicket_WhenNotFound_ReturnsNull()
    {
        MockRepositoryHelper.SetupNotFound(_ticketRepo);
        var updateDto = new UpdateTicketDto { Title = "Updated" };

        var result = await _service.UpdateAsync("nonexistent", updateDto, "user1", "User");

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTicket_WhenNotOwnerAndNotAdmin_ThrowsUnauthorized()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "owner1");
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        var updateDto = new UpdateTicketDto { Title = "Updated" };

        var act = () => _service.UpdateAsync(ticket.Id, updateDto, "other-user", "User");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task DeleteTicket_WhenExists_DeletesSuccessfully()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "user1");
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);

        var result = await _service.DeleteAsync(ticket.Id, "user1", "User");

        result.Should().BeTrue();
        _ticketRepo.Verify(r => r.DeleteAsync(ticket.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteTicket_WhenNotFound_ReturnsFalse()
    {
        MockRepositoryHelper.SetupNotFound(_ticketRepo);

        var result = await _service.DeleteAsync("nonexistent", "user1", "User");

        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteTicket_WhenNotOwnerAndNotAdmin_ThrowsUnauthorized()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "owner1");
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);

        var act = () => _service.DeleteAsync(ticket.Id, "other-user", "User");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task GetAll_ReturnsAllTickets()
    {
        var tickets = new List<Ticket>
        {
            TestDataBuilder.CreateTicket(),
            TestDataBuilder.CreateTicket()
        };
        MockRepositoryHelper.SetupGetAll(_ticketRepo, tickets);

        var result = await _service.GetAllAsync();

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_WithStatusFilter_ReturnsFilteredTickets()
    {
        var openTickets = new List<Ticket> { TestDataBuilder.CreateTicket(status: TicketStatus.Open) };
        _ticketRepo.Setup(r => r.GetByStatusAsync(TicketStatus.Open)).ReturnsAsync(openTickets);

        var result = await _service.GetAllAsync(status: TicketStatus.Open);

        result.Should().HaveCount(1);
        _ticketRepo.Verify(r => r.GetByStatusAsync(TicketStatus.Open), Times.Once);
    }

    [Fact]
    public async Task GetAll_WithCategoryFilter_ReturnsFilteredTickets()
    {
        var categoryId = "cat-1";
        var tickets = new List<Ticket> { TestDataBuilder.CreateTicket(categoryId: categoryId) };
        _ticketRepo.Setup(r => r.GetByCategoryAsync(categoryId)).ReturnsAsync(tickets);

        var result = await _service.GetAllAsync(categoryId: categoryId);

        result.Should().HaveCount(1);
        _ticketRepo.Verify(r => r.GetByCategoryAsync(categoryId), Times.Once);
    }

    [Fact]
    public async Task CloseTicket_SetsStatusToClosed()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "user1", status: TicketStatus.Open);
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);

        var result = await _service.CloseAsync(ticket.Id, "user1", "User");

        result.Should().NotBeNull();
        result!.Status.Should().Be(TicketStatus.Closed);
        result.UpdatedDate.Should().NotBeNull();
        _ticketRepo.Verify(r => r.UpdateAsync(It.IsAny<Ticket>()), Times.Once);
    }

    [Fact]
    public async Task CloseTicket_WhenNotFound_ReturnsNull()
    {
        MockRepositoryHelper.SetupNotFound(_ticketRepo);

        var result = await _service.CloseAsync("nonexistent", "user1", "User");

        result.Should().BeNull();
    }

    [Fact]
    public async Task CloseTicket_WhenNotOwnerAndNotAdmin_ThrowsUnauthorized()
    {
        var ticket = TestDataBuilder.CreateTicket(authorId: "owner1");
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);

        var act = () => _service.CloseAsync(ticket.Id, "other-user", "User");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
