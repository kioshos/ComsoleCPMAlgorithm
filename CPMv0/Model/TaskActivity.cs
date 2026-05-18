namespace CPMv0;

public class TaskActivity
{
    private static int _nextId = 0;
    public int Id { get; private set; }
    public FuzzyDuration Duration { get; set; }
    
    public double FinalDuration { get; set; }

    public double RiskLevel { get; set; } = 0.5; // lambda
    public IEnumerable<TaskActivity> Predecessors { get; set; } 
    
    public List<ResourceRequirement> ResourceRequirements { get; set; }

    public TaskActivity(IEnumerable<TaskActivity> predecessors)
    {
        Id = _nextId++;
        Predecessors = predecessors;             
    }

    public TaskActivity()
    {
        Id = _nextId++;
        Predecessors = new List<TaskActivity>();
        ResourceRequirements = new List<ResourceRequirement>();
    }

    public void AssignResource(Resource resource, double amount)
    {
        ResourceRequirements.Add(new ResourceRequirement()
        {
            Resource = resource,
            Amount = amount
        });
    }
}