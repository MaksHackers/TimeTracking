namespace TimeTracking.Entities;

public class Contract
{
    public int Id { get; private set; }
    public string Client { get; private set; }
    public int ManagerId { get; private set; }
    public List<Employee> EmployeesId { get; private set; }
    public decimal Budget { get; private set; }

    public static Contract CreateContract(int id, string client, int managerId, List<Employee> employeesId,decimal budget)
    {
        return new Contract
        {
            Id = id,
            Client = client,
            ManagerId = managerId,
            EmployeesId = employeesId,
            Budget = budget
        };
    }
}