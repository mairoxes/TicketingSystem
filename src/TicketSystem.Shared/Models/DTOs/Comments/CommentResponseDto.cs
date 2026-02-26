namespace TicketSystem.Shared.Models.DTOs.Comments;

public class CommentResponseDto
{
    public string Id { get; set; } = null!;
    public string TicketId { get; set; } = null!;
    public string AuthorId { get; set; } = null!;
    public string AuthorName { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
