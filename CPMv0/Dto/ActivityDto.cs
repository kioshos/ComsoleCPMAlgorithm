namespace CPMv0;

public sealed class ActivityDto
{
    public string Name { get; init; }
    public string[] Predecessors { get; init; }
    public int Duration { get; init; }
    
    public double RiskLevel { get; set; } = 0.5; // lambda
    public ResourceRequirementDto[] ResourceRequirements { get; init; }
}