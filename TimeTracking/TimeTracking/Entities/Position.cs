using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTracking.Entities;

public class Position
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int Salary { get; private set; }

    public static Position CreatePosition(int id, string name, string description, int salary)
    {
        return new Position
        {
            Id = id,
            Name = name ?? string.Empty,
            Description = description ?? string.Empty,
            Salary = salary
        };
    }
}
