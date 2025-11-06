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

    public IEnumerable<Contract> ReadContracts(string? client = null, int? managerId = null)
    {
        return []; 
    }
}
