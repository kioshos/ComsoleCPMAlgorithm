using System.Text.Json;

namespace CPMv0;

public class JsonActivityReader : IActivityReader
{
    public List<ActivityDTO> Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException();
        
        var jsonString = File.ReadAllText(path);
        
        return JsonSerializer.Deserialize<List<ActivityDTO>>(jsonString) 
               ?? new List<ActivityDTO>();
    }
}