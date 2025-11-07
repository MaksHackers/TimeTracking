using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracking.Entities;

namespace TimeTracking.Repositories.Implementations;

public class ContractEmployeeRepository : IContractEmployeeRepository
{
    public void CreateEmployee(Employee employee)
    {
    }

    public IEnumerable<Employee> ReadEmployees(int? contractId = null, int? employeeId = null)
    {
        return [];
    }
}
