using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerManagerAPI.Models;

public class Component
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(300)]
    public string? Description { get; set; }

    // Foreign Keys
    public int ComponentManufacturerId { get; set; }

    public int ComponentTypeId { get; set; }

    // Navigation properties
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    public ComponentType ComponentType { get; set; } = null!;

    public ICollection<PcComponent> PcComponents { get; set; }
        = new List<PcComponent>();
}