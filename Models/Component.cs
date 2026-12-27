namespace DesignPipelineSystems.Models;

public sealed class Component
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public double Diameter { get; set; }
    public string Material { get; set; } = "";
    public double Efficiency { get; set; } = 0.8;
    public double LocalResistance { get; set; } = 0.5;
    public double PowerW { get; set; } = 10;
}