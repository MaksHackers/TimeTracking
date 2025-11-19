using TimeTracking.Entities;
using TimeTracking.Entities.Enums;

namespace TimeTracking.Repositories.Implementations;

public class TimeEntryRepository : ITimeEntryRepository
{
    public void CreateTimeEntry(TimeEntry timeEntry)
    {
    }

    public IEnumerable<TimeEntry> ReadTimeEntries(int? employeeId = null, int? contractId = null, ActivityType? activityType = null)
    {
        return [];
    }
}
