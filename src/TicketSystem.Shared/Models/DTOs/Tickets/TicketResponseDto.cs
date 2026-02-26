using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.Shared.Models.DTOs.Tickets;

public class TicketResponseDto
{
    public string Id { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string AuthorId { get; set; } = null!;
    public string AuthorName { get; set; } = null!;
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string CategoryId { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
    public TicketPriority Priority { get; set; }
    public string? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }
    public TicketStatus Status { get; set; }
}
