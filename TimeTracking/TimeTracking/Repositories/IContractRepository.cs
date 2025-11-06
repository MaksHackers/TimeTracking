using TimeTracking.Entities;

namespace TimeTracking.Repositories;

public interface IContractRepository
{
    IEnumerable<Contract> ReadContracts(string? client = null, int? managerId = null);

    void CreateContract(Contract contract);
}
