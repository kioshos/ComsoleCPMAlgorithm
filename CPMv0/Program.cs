using CPMv0;
using CPMv0.Interfaces;
using CPMv0.PSO;
using CPMv0.Repository;

internal class Program 
{
    public static void Main(string[] args)
    {
        IActivityReader activityReader = new JsonActivityReader();
        IResourceReader resourceReader = new JsonResourceReader();
        IProjectReader projectReader = new JsonProjectReader();
        
        ProjectDto projectDto = projectReader.Read("project.json");
        List<ResourceDto> resourceDto = resourceReader.Read("resources.json");
        List<ActivityDto> activityDto = activityReader.Read("activity.json");
        
        
        List<TaskActivity> activities = MapActivitiesDto(activityDto);

        var dictionary = GraphBuilder.BuildAdjacencyList(activities);
        
        Project project = AssembleProject(projectDto,resourceDto,activityDto);
        
        foreach (var pair in dictionary)
        {
            Console.WriteLine($"Activity {pair.Key.Id}");
            Console.WriteLine("Predecessors: " +  string.Join(", ", 
                pair.Value.Predecessors
                .Select(predecessor => predecessor.Id)));
            Console.WriteLine("Successors: " +  string.Join(", ", 
                pair.Value.Successors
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
        
        Console.WriteLine("Critical path: " + string.Join(", ", 
            criticalPath.Select(node => node.Id)));

        FuzzyDuration duration = new FuzzyDuration(8,0); // !
        FuzzyDuration duration2 = new FuzzyDuration(5, 0.9); // !
        
        Console.WriteLine("Duration: " + duration);
        Console.WriteLine("Duration2: " + duration2);
        Console.WriteLine(duration + duration2);
        
        Console.WriteLine("Final Task Duration: " + duration.Defuzzification());
        /*Repository<Resource> repository = new Repository<Resource>();

        repository.Add(new Resource(){Name = "Resource 1"});
        repository.Add(new Resource(){Name = "Resource 2"});
        repository.Add(new Resource(){Name = "Resource 3"});
        repository.Add(new Resource(){Name = "Resource 4"});
        repository.Add(new Resource(){Name = "Resource 5"});
        repository.Add(new Resource(){Name = "Resource 6"});
        repository.Add(new Resource(){Name = "Resource 7"});*/

        //List<Resource> resources = repository.GetAll();
        
      //  Console.WriteLine("Resources: " + string.Join(", ", 
            //resources.Select(resource => resource.Name)));
            Particle p1 = new Particle(8);
            
            Console.WriteLine("Particle: " + p1);

    }

    private static List<TaskActivity> MapActivitiesDto(List<ActivityDto> input)
    {
        var activityDict = input.ToDictionary(
            dto => dto.Name,
            dto => new TaskActivity()
        );

        foreach (var dto in input)
        {
            var activity = activityDict[dto.Name];
            activity.Duration = new FuzzyDuration(dto.Duration, dto.RiskLevel);
            activity.Predecessors = dto.Predecessors.Select(p => activityDict[p]).ToList();
        }

        List<TaskActivity> activities = activityDict.Values.ToList();

        return activities;
    }

    public static Project AssembleProject(ProjectDto projectDto, 
        List<ResourceDto> resourceDto, List<ActivityDto> activitiesDto)
    {
        Project project = new Project(projectDto.Name, projectDto.Description);
        Dictionary<int,Resource> resources = new Dictionary<int,Resource>{};

        for (int i = 0; i < resourceDto.Count; i++)
        { 
            Resource tmp = new Resource()
            {
                Name = resourceDto[i].Name, 
                Description = resourceDto[i].Description,
                Amount =  resourceDto[i].Amount
            };
            
           project.AddResource(tmp);
           resources[tmp.Id] = tmp;
          
        }
        
        var activityMap = new Dictionary<string, TaskActivity>();

        foreach (var activityDto in activitiesDto)
        {
            var task = new TaskActivity()
            {
                Duration = new FuzzyDuration(activityDto.Duration, 0.5),
            };
            
            activityMap[activityDto.Name] = task;
            
            project.AddTask(task);
        }

        foreach (var activityDto in activitiesDto)
        {
            var task = activityMap[activityDto.Name];
            
            task.Predecessors = activityDto.Predecessors.Select(p => activityMap[p]).ToList();

            task.Resources = (activityDto.ResourceIds ?? Array.Empty<int>()).Select(id => resources[id]).ToList();
        }

        return project;
    }
}