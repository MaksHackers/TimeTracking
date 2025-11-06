using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TimeTracking.Entities;
using TimeTracking.Entities.Enums;

namespace TimeTracking.Repositories.Implementations;

public class ProjectRepository : IProjectRepository
{
    public void CreateProject(Project position)
    {
    }

    public void DeleteProject(int id)
    {
    }

    public Project ReadProjectById(int id)
    {
        return Project.CreateProject(0, string.Empty, 0, DateTime.MinValue, ProjectType.NewProducts);
    }

    public IEnumerable<Project> ReadProjects()
    {
        return [];
    }

    public void UpdateProject(Project position)
    {
    }
}
