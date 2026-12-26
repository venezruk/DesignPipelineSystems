namespace DesignPipelineSystems.Models;

public sealed class CimModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Version { get; set; } = "0.1";
}