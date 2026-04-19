namespace CPMv0;

public class TaskActivity
{
    private static int _nextId = 0;
    public int Id { get; private set; }
    public int Duration { get; set; }
    public IEnumerable<TaskActivity> Predecessors { get; set; } 
    
    public List<Resource> Resources { get; set; }

    public TaskActivity(IEnumerable<TaskActivity> predecessors)
    {
        Id = _nextId++;
        Predecessors = predecessors;             
    }

    public TaskActivity()
    {
        Id = _nextId++;
        Predecessors = new List<TaskActivity>();
        Resources = new List<Resource>();
    }

    public void AssignResource(Resource resource)
    {
        Resources.Add(resource);
    }
}