using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TicketSystem.Shared.Models.Enums;

namespace TicketSystem.Shared.Models.Entities;

public class Ticket
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = null!;

    [Required]
    public string AuthorId { get; set; } = null!;

    public string AuthorName { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    [Required]
    public string CategoryId { get; set; } = null!;

    public string CategoryName { get; set; } = null!;

    public TicketPriority Priority { get; set; }

    public string? AssignedToId { get; set; }

    public string? AssignedToName { get; set; }

    public TicketStatus Status { get; set; }
}
