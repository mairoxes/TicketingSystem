using Moq;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.Shared.Models.Entities;

namespace TicketSystem.Tests.Helpers;

public static class MockRepositoryHelper
{
    public static void SetupGetById(Mock<ITicketRepository> mock, Ticket? entity)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(entity);
    }

    public static void SetupGetById(Mock<ICategoryRepository> mock, Category? entity)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(entity);
    }

    public static void SetupGetById(Mock<ICommentRepository> mock, Comment? entity)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(entity);
    }

    public static void SetupGetById(Mock<IUserRepository> mock, User? entity)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync(entity);
    }

    public static void SetupGetAll(Mock<ITicketRepository> mock, List<Ticket> items)
    {
        mock.Setup(r => r.GetAllAsync()).ReturnsAsync(items);
    }

    public static void SetupGetAll(Mock<ICategoryRepository> mock, List<Category> items)
    {
        mock.Setup(r => r.GetAllAsync()).ReturnsAsync(items);
    }

    public static void SetupNotFound(Mock<ITicketRepository> mock)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Ticket?)null);
    }

    public static void SetupNotFound(Mock<ICategoryRepository> mock)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Category?)null);
    }

    public static void SetupNotFound(Mock<ICommentRepository> mock)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Comment?)null);
    }

    public static void SetupNotFound(Mock<IUserRepository> mock)
    {
        mock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
    }
}
