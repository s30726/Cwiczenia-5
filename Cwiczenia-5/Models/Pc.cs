using System.ComponentModel.DataAnnotations;

namespace ComputerManagerAPI.Models;

public class Pc
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    public decimal Weight { get; set; }

    public int Warranty { get; set; }

    public DateTime CreatedAt { get; set; }

    public int Stock { get; set; }

    // Navigation property
    public ICollection<PcComponent> PcComponents { get; set; }
        = new List<PcComponent>();
}