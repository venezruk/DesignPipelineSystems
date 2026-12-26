namespace DesignPipelineSystems.Models;

public sealed class DesignResult
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public double EF { get; set; }     // производительность
    public double ES { get; set; }     // энергопотребление
    public bool IsValid { get; set; }
    public string Specification { get; set; } = "";
}