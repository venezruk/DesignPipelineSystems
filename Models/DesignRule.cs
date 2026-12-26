namespace DesignPipelineSystems.Models;

public sealed class DesignRule
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Expression { get; set; } = "";  // заглушка
    public string Description { get; set; } = "";
}