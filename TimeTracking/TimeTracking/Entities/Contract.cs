namespace TimeTracking.Entities;

public class Contract
{
    public int Id { get; private set; }
    public string Client { get; private set; }
    public int ManagerId { get; private set; }
    public List<Employee> EmployeesId { get; private set; }
    public IEnumerable<ContractEmployee> ContractEmployee { get; private set; } = [];
    public decimal Budget { get; private set; }

    public static Contract CreateEntity(int id, string client, int managerId, List<Employee> employeesId, IEnumerable<ContractEmployee> contractEmployee, decimal budget)
    {
        return new Contract
        {
            Id = id,
            Client = client,
            ManagerId = managerId,
            EmployeesId = employeesId,
            ContractEmployee = contractEmployee,
            Budget = budget
        };
    }
}