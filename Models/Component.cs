namespace DesignPipelineSystems.Models;

public sealed class Component
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";       // труба, насос, клапан...
    public double Diameter { get; set; }
    public string Material { get; set; } = "";
}