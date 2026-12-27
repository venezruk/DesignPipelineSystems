namespace DesignPipelineSystems.Models;

public sealed class MaterialFlow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public double Quantity { get; set; }
    public string Substance { get; set; } = "";
}