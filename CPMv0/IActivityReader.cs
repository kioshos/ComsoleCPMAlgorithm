namespace CPMv0;

public interface IActivityReader
{
    List<ActivityDTO> Read(string path);
}