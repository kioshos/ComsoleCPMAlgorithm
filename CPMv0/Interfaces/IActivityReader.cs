namespace CPMv0;

public interface IActivityReader
{
    List<ActivityDto> Read(string path);
}