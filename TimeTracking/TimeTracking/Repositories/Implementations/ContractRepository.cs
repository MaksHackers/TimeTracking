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

    public void DeleteEmployee(int id)
    {
    }

    public IEnumerable<Contract> ReadContracts()
    {
        return [];
    }

    public Contract ReadPositionById(int id)
    {
        return Contract.CreateEntity(0, string.Empty, 0, 0, null, null, 0);
    }

    public void UpdateEmployee(Contract contracts)
    {
    }
}
