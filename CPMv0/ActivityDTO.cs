namespace CPMv0;

public class ActivityDTO
{
    public string Name { get; set; }
    public string[] Predecessors { get; set; }
    public int Duration { get; set; }
}