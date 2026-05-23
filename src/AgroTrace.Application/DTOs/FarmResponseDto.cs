namespace AgroTrace.Application.DTOs;

public class FarmResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal TotalArea { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}