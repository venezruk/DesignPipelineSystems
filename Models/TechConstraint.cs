namespace DesignPipelineSystems.Models;

public sealed class TechConstraint
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public double MinValue { get; set; }
    public double MaxValue { get; set; }
    public string Unit { get; set; } = "";
}