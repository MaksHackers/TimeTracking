namespace TimeTracking.Entities;

public class Contract
{
    public int Id { get; private set; }
    public string Client { get; private set; }
    public int ProjectId { get; private set; }
    public IEnumerable<ContractEmployee> ContractEmployee { get; private set; } = [];
    public decimal Budget { get; private set; }

    public static Contract CreateOperation(int id, string client, int projectId, IEnumerable<ContractEmployee> contractEmployee, decimal budget)
    {
        return new Contract
        {
            Id = id,
            Client = client,
            ProjectId = projectId,
            ContractEmployee = contractEmployee,
            Budget = budget
        };
    }
}