using TimeTracking.Entities.Enums;

namespace TimeTracking.Entities;

public class TimeEntry
{
    public int Id { get; private set; }
    public int EmployeeId { get; private set; }
    public int ContractId { get; private set; }
    public decimal Hours { get; private set; }
    public ActivityType Type { get; private set; }

    public static TimeEntry CreateTimeEntry(int id, int employeeId, int contractId, decimal hours, ActivityType type)
    {
        return new TimeEntry
        {
            Id = id,
            EmployeeId = employeeId,
            ContractId = contractId,
            Hours = hours,
            Type = type
        };
    }
}
