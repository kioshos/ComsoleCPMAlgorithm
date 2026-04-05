namespace CPMv0;

public class PathInfo
{
    public int EarliestStart { get; set; }
    public int EarliestFinish { get; set; }
    public int LatestStart { get; set; }
    public int LatestFinish { get; set; }

    public int Slack
    {
        get
        {
            return LatestStart - EarliestStart;
        }
    }

    public IEnumerable<TaskActivity> Predecessors { get; private set; } 
    public IEnumerable<TaskActivity> Successors { get; private set; }

    public PathInfo(IEnumerable<TaskActivity> predecessors, IEnumerable<TaskActivity> successors)
    {
        Predecessors = predecessors;
        Successors = successors;
    }
}