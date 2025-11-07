using TimeTracking.Entities;

namespace TimeTracking.Repositories;

public interface IContractEmployeeRepository
{
    IEnumerable<Employee> ReadEmployees(int? contractId = null, int? employeeId = null);

    void CreateEmployee(Employee employee);
}
