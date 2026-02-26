using TicketSystem.Shared.Models.DTOs.Comments;

namespace TicketSystem.Shared.Models.DTOs.Tickets;

public class TicketDetailDto
{
    public TicketResponseDto Ticket { get; set; } = null!;
    public List<CommentResponseDto> Comments { get; set; } = [];
}
