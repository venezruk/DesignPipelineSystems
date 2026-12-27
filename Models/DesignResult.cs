using System;
using System.Collections.Generic;

namespace DesignPipelineSystems.Models;

public sealed class DesignResult
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UserId { get; set; }
    public User? User { get; set; }
    public int? PipelineSystemId { get; set; }
    public PipelineSystem? PipelineSystem { get; set; }
    public double EF { get; set; }
    public double ES { get; set; }
    public bool IsValid { get; set; }
    public string Specification { get; set; } = "";

    public List<DesignResultComponent> Components { get; set; } = new();
    public List<DesignResultRule> Rules { get; set; } = new();
    public List<DesignResultConstraint> Constraints { get; set; } = new();
}

public sealed class DesignResultComponent
{
    public int DesignResultId { get; set; }
    public DesignResult? DesignResult { get; set; }
    public int ComponentId { get; set; }
    public Component? Component { get; set; }
    public int Quantity { get; set; } = 1;
}

public sealed class DesignResultRule
{
    public int DesignResultId { get; set; }
    public DesignResult? DesignResult { get; set; }
    public int DesignRuleId { get; set; }
    public DesignRule? DesignRule { get; set; }
}

public sealed class DesignResultConstraint
{
    public int DesignResultId { get; set; }
    public DesignResult? DesignResult { get; set; }
    public int TechConstraintId { get; set; }
    public TechConstraint? TechConstraint { get; set; }
}