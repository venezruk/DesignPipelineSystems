namespace DesignPipelineSystems.Models;

public sealed class PipelineSystem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int? CimModelId { get; set; }
    public CimModel? CimModel { get; set; }
    public int ComponentCount { get; set; }
    public double Diameter { get; set; }
    public double Length { get; set; }
}