using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracking.Entities.Enums;

namespace TimeTracking.Entities;

public class Employee
{
    public int Id { get; private set; }
    public string FullName { get; private set; }
    public int PositionId { get; private set; }
    public int ContractId { get; private set; }
    public DateTime HireDate { get; private set; }
    public string Email { get; private set; } = string.Empty;

    public static Employee CreateEmployee(int id, string fullName, int positionId, int contractId, DateTime hireDate,string email)
    {
        return new Employee
        {
            Id = id,
            FullName = fullName,
            ContractId = contractId,
            PositionId = positionId,
            HireDate = hireDate,
            Email = email
        };
    }
}
