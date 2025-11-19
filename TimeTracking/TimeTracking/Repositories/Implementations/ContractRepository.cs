using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracking.Entities;

namespace TimeTracking.Repositories.Implementations;

public class ContractRepository : IContractRepository
{
    public void CreateContract(Contract contract)
    {
    }

    public void DeleteContract(int id)
    {
    }

    public IEnumerable<Contract> ReadContracts(int? employeeId = null, int? projectId = null, int? managerId = null, string? client = null)
    {
        return [];
    }
}
