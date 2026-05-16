using System.ComponentModel.DataAnnotations;

namespace ComputerManagerAPI.Models;

public class ComponentType
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    // Navigation property
    public ICollection<Component> Components { get; set; }
        = new List<Component>();
}