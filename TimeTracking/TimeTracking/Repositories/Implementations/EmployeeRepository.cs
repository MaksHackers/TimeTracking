using TimeTracking.Entities;

namespace TimeTracking.Repositories.Implementations;

public class EmployeeRepository : IEmployeeRepository
{
    public void CreateEmployee(Employee employee)
    {
    }

    public void DeleteEmployee(int id)
    {
    }

    public Employee ReadEmployeeById(int id)
    {
        return Employee.CreateEmployee(0, string.Empty, 0, DateTime.MinValue, string.Empty);
    }

    public IEnumerable<Employee> ReadEmployees()
    {
        return [];
    }

    public void UpdateEmployee(Employee employee)
    {
    }
}
