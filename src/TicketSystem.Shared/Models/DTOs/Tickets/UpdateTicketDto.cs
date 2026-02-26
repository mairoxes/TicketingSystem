using System.ComponentModel.DataAnnotations;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.Shared.Models.DTOs.Tickets;

public class UpdateTicketDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public string? CategoryId { get; set; }

    public TicketPriority? Priority { get; set; }

    public string? AssignedToId { get; set; }

    public TicketStatus? Status { get; set; }
}
