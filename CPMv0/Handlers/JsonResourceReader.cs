using System.Text.Json;
using CPMv0.Interfaces;

namespace CPMv0;

public class JsonResourceReader : IResourceReader
{
    public List<ResourceDto> Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException();
        
        var jsonString = File.ReadAllText(path);
        
        return JsonSerializer.Deserialize<List<ResourceDto>>(jsonString) 
               ?? new List<ResourceDto>();
    }
}