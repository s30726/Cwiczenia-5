namespace ComputerManagerAPI.DTOs.Responses;

public class PcComponentsResponseDto
{
    public int ComponentId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string ComponentType { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public int Amount { get; set; }
}