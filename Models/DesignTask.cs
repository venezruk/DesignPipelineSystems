namespace DesignPipelineSystems.Models;

public sealed class DesignTask
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int PipelineSystemId { get; set; }
    public PipelineSystem? PipelineSystem { get; set; }
    public double EFMin { get; set; }
    public double ESMax { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Черновик";
}