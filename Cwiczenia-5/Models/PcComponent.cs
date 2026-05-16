namespace ComputerManagerAPI.Models;

public class PcComponent
{
    // Composite Key
    public int PcId { get; set; }

    public int ComponentId { get; set; }

    public int Amount { get; set; }

    // Navigation properties
    public Pc Pc { get; set; } = null!;

    public Component Component { get; set; } = null!;
}