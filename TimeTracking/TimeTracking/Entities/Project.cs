using TimeTracking.Entities.Enums;

namespace TimeTracking.Entities;

public class Project
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; }
    public ProjectType Type { get; private set; }

    public static Project CreateEntity(int id, string name, DateTime startDate, ProjectType type)
    {
        return new Project
        {
            Id = id,
            Name = name,
            StartDate = startDate, 
            Type = type
        };
    }
}
