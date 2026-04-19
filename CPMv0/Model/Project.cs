namespace CPMv0;

public class Project
{
    private static int _nextId = 0;
    public int Id { get; private set; }
    public string Name { get; set; }
    public string Description { get; set; }
    private List<Resource> _resources { get; set; }
    private List<TaskActivity> _tasks { get; set; }

    public Project()
    {
        Id = _nextId++;
        _resources = new List<Resource>();
        _tasks = new List<TaskActivity>();
    }

    public Project(string name,  string description)
    {
        Id = _nextId++;
        _resources = new List<Resource>();
        _tasks = new List<TaskActivity>();
        
        Name = name;
        Description = description;
    }
    
    public IReadOnlyList<Resource> Resources => _resources;
    public IReadOnlyList<TaskActivity> Tasks => _tasks;
    public void AddResource(Resource resource)
    {
        _resources.Add(resource);
    }

    public void AddTask(TaskActivity task)
    {
        _tasks.Add(task);
    }
    public Resource GetResourceById(int resourceId)
    {
        return Resources.FirstOrDefault(x => x.Id == resourceId);
    }
}