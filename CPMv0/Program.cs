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
        
        Project project = AssembleProject(projectDto,resourceDto,activityDto);

        var dictionary = GraphBuilder.BuildAdjacencyList(project.Tasks.ToList());
    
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

        var scheduler = new ResourceScheduler(dictionary, project.Resources);

        var orderedTasks = cpm.GetTopologicalOrder();
        
        var schedule = scheduler.Build(orderedTasks);
        
        Console.WriteLine("--- RESOURCE-CONSTRAINED SCHEDULE ---");

        foreach (var s in schedule)
        {
            Console.WriteLine($"Task {s.Activity.Id}: {s.Start} - {s.Finish}");
        }
        
        
        
        FuzzyDuration duration = new FuzzyDuration(8,0); // !
        FuzzyDuration duration2 = new FuzzyDuration(5, 0.9); // !
        
        Console.WriteLine("Duration: " + duration);
        Console.WriteLine("Duration2: " + duration2);
        Console.WriteLine(duration + duration2);
        
        Console.WriteLine("Final Task Duration: " + duration.Defuzzification());
        
        Console.WriteLine("\n--- ЗАПУСК PSO ОПТИМІЗАЦІЇ ---");
        SwarmHandler swarmHandler = new SwarmHandler();
        
        // Запускаємо наш рій на 50 ітерацій (щоб не чекати довго)
        Particle bestSchedule = swarmHandler.RunOptimization(project.Tasks.ToList(), dictionary, project.Resources.ToList(), 50);
        
        Console.WriteLine("Найкращий знайдений час виконання проєкту: " + bestSchedule.BestFitness);
        Console.WriteLine("Пріоритети завдань (PSO Position): " + string.Join(", ", bestSchedule.Position.Select(p => p.ToString("F2"))));
        
        
    }
    public static Project AssembleProject(
        ProjectDto projectDto,
        List<ResourceDto> resourceDto,
        List<ActivityDto> activityDto)
    {
        var project = new Project(projectDto.Name, projectDto.Description);

        var resourceMap = new Dictionary<int, Resource>();

        foreach (var dto in resourceDto)
        {
            var resource = new Resource
            {
                Name = dto.Name,
                Description = dto.Description,
                Amount = dto.Amount
            };

            project.AddResource(resource);
            resourceMap[resource.Id] = resource;
        }

        var activityMap = new Dictionary<string, TaskActivity>();

        foreach (var dto in activityDto)
        {
            var task = new TaskActivity
            {
                Duration = new FuzzyDuration(dto.Duration, dto.RiskLevel),
                ResourceRequirements = new List<ResourceRequirement>()
            };

            activityMap[dto.Name] = task;
            project.AddTask(task);
        }

        foreach (var dto in activityDto)
        {
            var task = activityMap[dto.Name];

            task.Predecessors = (dto.Predecessors ?? Array.Empty<string>())
                .Select(p => activityMap[p])
                .ToList();

            task.ResourceRequirements =
                (dto.ResourceRequirements ?? Array.Empty<ResourceRequirementDto>())
                .Select(r => new ResourceRequirement
                {
                    Resource = resourceMap[r.ResourceId],
                    Amount = r.Amount
                })
                .ToList();
        }

        return project;
    }
}