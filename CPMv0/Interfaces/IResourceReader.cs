namespace CPMv0.Interfaces;

public interface IResourceReader
{
    List<ResourceDto> Read(string path);
}