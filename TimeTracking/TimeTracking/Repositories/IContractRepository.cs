using TimeTracking.Entities;

namespace TimeTracking.Repositories;

public interface IContractRepository
{
    IEnumerable<Contract> ReadContracts();

    Contract ReadPositionById(int id);

    void CreateContract(Contract contract);

    void UpdateEmployee(Contract contracts);

    void DeleteEmployee(int id);
}
