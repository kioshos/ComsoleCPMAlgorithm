using CPMv0;
using CPMv0.Repository;

internal class Program 
{
    public static void Main(string[] args)
    {
        IActivityReader reader = new JsonActivityReader();
        
        List<ActivityDTO> activityDtos = reader.Read("graph.json");
        List<TaskActivity> activities = MapActivitiesDto(activityDtos);

        var dictionary = GraphBuilder.BuildAdjacencyList(activities);

        foreach (var pair in dictionary)
        {
            Console.WriteLine($"Activity {pair.Key.Id}");
            Console.WriteLine("Predecessors: " +  string.Join(", ", pair.Value.Predecessors
                .Select(predecessor => predecessor.Id)));
            Console.WriteLine("Successors: " +  string.Join(", ", pair.Value.Successors
                .Select(successors => successors.Id)));
        }

        CPMBuilder cpm = new CPMBuilder(dictionary);
        
        cpm.Build();
        
        foreach (var activity in dictionary)
        {
            Console.WriteLine($"Activity {activity.Key.Id}");
            Console.WriteLine("ES: " +  activity.Value.EarliestStart);
            Console.WriteLine("EF: " +  activity.Value.EarliestFinish);
            Console.WriteLine("LS: " +  activity.Value.LatestStart);
            Console.WriteLine("LF: " +  activity.Value.LatestFinish);
            Console.WriteLine("Slack: " + activity.Value.Slack);
        }

        List<TaskActivity> criticalPath = cpm.GetCriticalPath();
        
        Console.WriteLine("Critical path: " + string.Join(", ", criticalPath.Select(node => node.Id)));

        FuzzyDuration duration = new FuzzyDuration(8);
        FuzzyDuration duration2 = new FuzzyDuration(5);
        Console.WriteLine("Duration: " + duration);
        Console.WriteLine("Duration2: " + duration2);
        Console.WriteLine(duration + duration2);
        
        Repository<Resource> repository = new Repository<Resource>();

        repository.Add(new Resource(){Name = "Resource 1"});
        repository.Add(new Resource(){Name = "Resource 2"});
        repository.Add(new Resource(){Name = "Resource 3"});
        repository.Add(new Resource(){Name = "Resource 4"});
        repository.Add(new Resource(){Name = "Resource 5"});
        repository.Add(new Resource(){Name = "Resource 6"});
        repository.Add(new Resource(){Name = "Resource 7"});

        List<Resource> resources = repository.GetAll();
        
        Console.WriteLine("Resources: " + string.Join(", ", resources.Select(resource => resource.Name)));


    }

    private static List<TaskActivity> MapActivitiesDto(List<ActivityDTO> input)
    {
        var activityDict = input.ToDictionary(
            dto => dto.Name,
            dto => new TaskActivity()
        );

        foreach (var dto in input)
        {
            var activity = activityDict[dto.Name];
            activity.Duration = dto.Duration;
            activity.Predecessors = dto.Predecessors.Select(p => activityDict[p]).ToList();
        }

        List<TaskActivity> activities = activityDict.Values.ToList();

        return activities;
    }
}