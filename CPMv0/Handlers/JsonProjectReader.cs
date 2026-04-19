using System.Text.Json;
using CPMv0.Interfaces;

namespace CPMv0;

public class JsonProjectReader : IProjectReader
{
    public ProjectDto Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException();
        
        var jsonString = File.ReadAllText(path);
        
        return JsonSerializer.Deserialize<ProjectDto>(jsonString) 
               ?? new ProjectDto();
    }
}