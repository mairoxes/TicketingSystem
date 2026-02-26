using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Shared.Models.DTOs.Comments;

public class UpdateCommentDto
{
    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = null!;
}
