using TimeTracking.Entities;
using TimeTracking.Entities.Enums;

namespace TimeTracking.Repositories;

public interface IContractRepository
{
    IEnumerable<Contract> ReadContracts(int? employeeId = null, int? projectId = null, int? managerId = null, string? client = null);

    void CreateContract(Contract contract);

    void DeleteContract(int id);
}
