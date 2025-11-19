using TimeTracking.Entities;
using TimeTracking.Entities.Enums;

namespace TimeTracking.Repositories;

public interface ITimeEntryRepository
{
    IEnumerable<TimeEntry> ReadTimeEntries(int? employeeId = null, int? contractId = null, ActivityType? activityType = null);

    void CreateTimeEntry(TimeEntry timeEntry);
}
