using FluentAssertions;
using Moq;
using TicketSystem.API.Repositories.Interfaces;
using TicketSystem.API.Services.Implementations;
using TicketSystem.Shared.Models.DTOs.Comments;
using TicketSystem.Shared.Models.Entities;
using TicketSystem.Tests.Helpers;

namespace TicketSystem.Tests.Unit.Services;

public class CommentServiceTests
{
    private readonly Mock<ICommentRepository> _commentRepo = new();
    private readonly Mock<ITicketRepository> _ticketRepo = new();
    private readonly CommentService _service;

    public CommentServiceTests()
    {
        _service = new CommentService(_commentRepo.Object, _ticketRepo.Object);
    }

    [Fact]
    public async Task CreateComment_WithValidData_ReturnsComment()
    {
        var ticket = TestDataBuilder.CreateTicket();
        _ticketRepo.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);
        _commentRepo.Setup(r => r.CreateAsync(It.IsAny<Comment>()))
            .ReturnsAsync((Comment c) => { c.Id = "generated-id"; return c; });
        var dto = new CreateCommentDto { Content = "Great ticket!" };

        var result = await _service.CreateAsync(ticket.Id, dto, "user1", "Test User");

        result.Should().NotBeNull();
        result!.Content.Should().Be("Great ticket!");
        result.AuthorId.Should().Be("user1");
        result.AuthorName.Should().Be("Test User");
        result.TicketId.Should().Be(ticket.Id);
    }

    [Fact]
    public async Task CreateComment_WhenTicketNotFound_ReturnsNull()
    {
        MockRepositoryHelper.SetupNotFound(_ticketRepo);
        var dto = new CreateCommentDto { Content = "Comment" };

        var result = await _service.CreateAsync("nonexistent", dto, "user1", "Test User");

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateComment_WhenAuthor_UpdatesContent()
    {
        var comment = TestDataBuilder.CreateComment(authorId: "user1");
        _commentRepo.Setup(r => r.GetByIdAsync(comment.Id)).ReturnsAsync(comment);
        var dto = new UpdateCommentDto { Content = "Updated content" };

        var result = await _service.UpdateAsync(comment.Id, dto, "user1");

        result.Should().NotBeNull();
        result!.Content.Should().Be("Updated content");
    }

    [Fact]
    public async Task UpdateComment_WhenNotAuthor_ThrowsUnauthorized()
    {
        var comment = TestDataBuilder.CreateComment(authorId: "author1");
        _commentRepo.Setup(r => r.GetByIdAsync(comment.Id)).ReturnsAsync(comment);
        var dto = new UpdateCommentDto { Content = "Updated" };

        var act = () => _service.UpdateAsync(comment.Id, dto, "other-user");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task UpdateComment_SetsUpdatedDate()
    {
        var comment = TestDataBuilder.CreateComment(authorId: "user1");
        _commentRepo.Setup(r => r.GetByIdAsync(comment.Id)).ReturnsAsync(comment);
        var dto = new UpdateCommentDto { Content = "Updated" };

        var before = DateTime.UtcNow;
        var result = await _service.UpdateAsync(comment.Id, dto, "user1");
        var after = DateTime.UtcNow;

        result!.UpdatedDate.Should().NotBeNull();
        result.UpdatedDate!.Value.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public async Task DeleteComment_WhenAuthor_DeletesSuccessfully()
    {
        var comment = TestDataBuilder.CreateComment(authorId: "user1");
        _commentRepo.Setup(r => r.GetByIdAsync(comment.Id)).ReturnsAsync(comment);

        var result = await _service.DeleteAsync(comment.Id, "user1");

        result.Should().BeTrue();
        _commentRepo.Verify(r => r.DeleteAsync(comment.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteComment_WhenNotAuthor_ThrowsUnauthorized()
    {
        var comment = TestDataBuilder.CreateComment(authorId: "author1");
        _commentRepo.Setup(r => r.GetByIdAsync(comment.Id)).ReturnsAsync(comment);

        var act = () => _service.DeleteAsync(comment.Id, "other-user");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task GetByTicketId_ReturnsCommentsForTicket()
    {
        var ticketId = "ticket-1";
        var comments = new List<Comment>
        {
            TestDataBuilder.CreateComment(ticketId: ticketId),
            TestDataBuilder.CreateComment(ticketId: ticketId)
        };
        _commentRepo.Setup(r => r.GetByTicketIdAsync(ticketId)).ReturnsAsync(comments);

        var result = await _service.GetByTicketIdAsync(ticketId);

        result.Should().HaveCount(2);
        result.Should().AllSatisfy(c => c.TicketId.Should().Be(ticketId));
    }

    [Fact]
    public async Task GetByTicketId_WhenNoComments_ReturnsEmptyList()
    {
        _commentRepo.Setup(r => r.GetByTicketIdAsync("ticket-1"))
            .ReturnsAsync(new List<Comment>());

        var result = await _service.GetByTicketIdAsync("ticket-1");

        result.Should().BeEmpty();
    }
}
