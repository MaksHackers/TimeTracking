using TimeTracking.Entities;

namespace TimeTracking.Repositories;

public interface ITimeEntryRepository
{
    IEnumerable<TimeEntry> ReadContracts(int? employeeId = null, int? contractId = null);

    void CreateTimeEntry(TimeEntry timeEntry);

    void DeleteTimeEntry(int id);
}
