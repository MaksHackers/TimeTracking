using TimeTracking.Entities;

namespace TimeTracking.Repositories;

public interface IProjectRepository
{
    IEnumerable<Project> ReadProjects();

    Project ReadProjectById(int id);

    void CreateProject(Project position);

    void UpdateProject(Project position);

    void DeleteProject(int id);
}
