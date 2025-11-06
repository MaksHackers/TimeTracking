using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracking.Entities;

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
}
