using FluentAssertions;
using Moq;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Implementations;
using TicketSystem.Shared.Models.DTOs.Categories;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Tests.Helpers;

namespace TicketSystem.Tests.Unit.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _categoryRepo = new();
    private readonly Mock<ITicketRepository> _ticketRepo = new();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _service = new CategoryService(_categoryRepo.Object, _ticketRepo.Object);
    }

    [Fact]
    public async Task CreateCategory_WithValidData_ReturnsCategory()
    {
        var dto = new CreateCategoryDto { Name = "Bug", Description = "Software defects" };
        _categoryRepo.Setup(r => r.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => { c.Id = "generated-id"; return c; });

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("Bug");
        result.Description.Should().Be("Software defects");
    }

    [Fact]
    public async Task UpdateCategory_WithValidData_UpdatesFields()
    {
        var category = TestDataBuilder.CreateCategory(name: "Old Name");
        _categoryRepo.Setup(r => r.GetByIdAsync(category.Id)).ReturnsAsync(category);
        var dto = new UpdateCategoryDto { Name = "New Name" };

        var result = await _service.UpdateAsync(category.Id, dto);

        result.Should().NotBeNull();
        result!.Name.Should().Be("New Name");
    }

    [Fact]
    public async Task UpdateCategory_WhenNotFound_ReturnsNull()
    {
        MockRepositoryHelper.SetupNotFound(_categoryRepo);
        var dto = new UpdateCategoryDto { Name = "New Name" };

        var result = await _service.UpdateAsync("nonexistent", dto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteCategory_WhenNoTickets_DeletesSuccessfully()
    {
        var category = TestDataBuilder.CreateCategory();
        _categoryRepo.Setup(r => r.GetByIdAsync(category.Id)).ReturnsAsync(category);
        _ticketRepo.Setup(r => r.GetByCategoryAsync(category.Id))
            .ReturnsAsync(new List<Ticket>());

        var (success, error) = await _service.DeleteAsync(category.Id);

        success.Should().BeTrue();
        error.Should().BeNull();
        _categoryRepo.Verify(r => r.DeleteAsync(category.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteCategory_WhenHasTickets_ReturnsError()
    {
        var category = TestDataBuilder.CreateCategory();
        _categoryRepo.Setup(r => r.GetByIdAsync(category.Id)).ReturnsAsync(category);
        _ticketRepo.Setup(r => r.GetByCategoryAsync(category.Id))
            .ReturnsAsync(new List<Ticket> { TestDataBuilder.CreateTicket() });

        var (success, error) = await _service.DeleteAsync(category.Id);

        success.Should().BeFalse();
        error.Should().Contain("Cannot delete category with existing tickets");
    }

    [Fact]
    public async Task DeleteCategory_WhenNotFound_ReturnsError()
    {
        MockRepositoryHelper.SetupNotFound(_categoryRepo);

        var (success, error) = await _service.DeleteAsync("nonexistent");

        success.Should().BeFalse();
        error.Should().Contain("Category not found");
    }

    [Fact]
    public async Task GetAll_ReturnsAllCategories()
    {
        var categories = new List<Category>
        {
            TestDataBuilder.CreateCategory(name: "Bug"),
            TestDataBuilder.CreateCategory(name: "Feature")
        };
        MockRepositoryHelper.SetupGetAll(_categoryRepo, categories);

        var result = await _service.GetAllAsync();

        result.Should().HaveCount(2);
    }
}
