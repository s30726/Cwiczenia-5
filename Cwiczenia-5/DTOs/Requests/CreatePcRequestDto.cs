using System.ComponentModel.DataAnnotations;

namespace ComputerManagerAPI.DTOs.Requests;

public class CreatePcRequestDto
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [Range(0.1, 1000)]
    public decimal Weight { get; set; }

    [Range(0, 120)]
    public int Warranty { get; set; }

    public DateTime CreatedAt { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}