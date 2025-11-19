using TimeTracking.Entities.Enums;

namespace TimeTracking.Entities;

public class ContractEmployee
{
    public int Id { get; private set; }
    public int EmployeeId { get; private set; }
    public string Position { get; private set; }

    public static ContractEmployee CreateElement(int id, int employeeId, string position)
    {
        return new ContractEmployee
        {
            Id = id,
            EmployeeId = employeeId,
            Position = position
        };
    }
}
