using TimeTracking.Entities;
using TimeTracking.Entities.Enums;

namespace TimeTracking.Repositories.Implementations;

public class TimeEntryRepository : ITimeEntryRepository
{
    public void CreateTimeEntry(TimeEntry timeEntry)
    {
    }

    public void DeleteTimeEntry(int id)
    {
    }

    public IEnumerable<TimeEntry> ReadContracts(int? employeeId = null, int? contractId = null)
    {
        return [];
    }

    public TimeEntry ReadPositionById(int id)
    {
        return TimeEntry.CreateTimeEntry(0, 0, 0, 0, ActivityType.None);
    }
}
