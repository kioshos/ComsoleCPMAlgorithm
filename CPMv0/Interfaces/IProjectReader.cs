namespace CPMv0.Interfaces;

public interface IProjectReader
{
    ProjectDto Read(string path);
}