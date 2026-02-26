using System.ComponentModel.DataAnnotations;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.Shared.Models.DTOs.Tickets;

public class CreateTicketDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = null!;

    [Required]
    public string CategoryId { get; set; } = null!;

    public TicketPriority Priority { get; set; }

    public string? AssignedToId { get; set; }
}
