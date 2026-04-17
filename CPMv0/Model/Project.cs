namespace CPMv0;

public class Project
{
    private static int _nextId = 0;
    public int Id { get; private set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Resource> Resources { get; set; }
    public List<TaskActivity> Tasks { get; set; }

    public Project()
    {
        Id = _nextId++;
    }
}