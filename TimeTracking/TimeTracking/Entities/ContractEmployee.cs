using TimeTracking.Entities.Enums;

namespace TimeTracking.Entities;

public class ContractEmployee
{
    public int ContractId { get; private set; }
    public int EmployeeId { get; private set; }
    public ProjectPosition Position { get; private set; }

    public static ContractEmployee CreateContract(int contractId, int employeeId, ProjectPosition position)
    {
        return new ContractEmployee
        {
            ContractId = contractId,
            EmployeeId = employeeId,
            Position = position
        };
    }
}
