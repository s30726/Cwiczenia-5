using System.ComponentModel.DataAnnotations;

namespace ComputerManagerAPI.Models;

public class ComponentManufacturer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public DateTime FoundationDate { get; set; }

    // Navigation property
    public ICollection<Component> Components { get; set; }
        = new List<Component>();
}