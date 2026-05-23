namespace AgroTrace.Application.DTOs;

public class CreateFarmDto
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal TotalArea { get; set; }
}