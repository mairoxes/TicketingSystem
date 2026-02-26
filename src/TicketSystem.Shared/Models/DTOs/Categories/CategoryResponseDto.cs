namespace TicketSystem.Shared.Models.DTOs.Categories;

public class CategoryResponseDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
}
