namespace DesignPipelineSystems.Models;

public sealed class VerificationResult
{
    public double RequiredEfficiency { get; set; }
    public double RequiredPower { get; set; }
    public double MinEfficiency { get; set; }
    public double MaxPower { get; set; }
    public bool IsEfficiencyOk { get; set; }
    public bool IsPowerOk { get; set; }
    public bool IsValid => IsEfficiencyOk && IsPowerOk;
    public string Log { get; set; } = "";
}