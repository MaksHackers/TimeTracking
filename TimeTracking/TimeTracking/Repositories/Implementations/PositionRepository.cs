using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracking.Entities;

namespace TimeTracking.Repositories.Implementations;

public class PositionRepository : IPositionRepository
{
    public void CreatePosition(Position position)
    {
    }

    public void DeletePosition(int id)
    {
    }

    public Position ReadPositionById(int id)
    {
        return Position.CreatePosition(0, string.Empty, string.Empty, 0);
    }

    public IEnumerable<Position> ReadPositions()
    {
        return [];
    }

    public void UpdatePosition(Position position)
    {
    }
}
