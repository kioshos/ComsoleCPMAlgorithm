using System.Text.Json;

namespace CPMv0;

public class JsonActivityReader : IActivityReader
{
    public List<ActivityDto> Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException();
        
        var jsonString = File.ReadAllText(path);
        
        return JsonSerializer.Deserialize<List<ActivityDto>>(jsonString) 
               ?? new List<ActivityDto>();
    }
}
