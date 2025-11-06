using TimeTracking.Entities.Enums;

namespace TimeTracking.Entities;

public class Project
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int ContractId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public ProjectType Type { get; private set; }

    public static Project CreateProject(int id, string name, int contractId, DateTime endDate, ProjectType type)
    {
        return new Project
        {
            Id = id,
            Name = name,
            ContractId = contractId,
            StartDate = DateTime.Now, 
            EndDate = endDate,
            Type = type
        };
    }
}
