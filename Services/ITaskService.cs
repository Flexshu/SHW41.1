using HW41._1.Models;

namespace HW41._1.Services
{
    public interface ITaskService
    {
        IEnumerable<ProjectTask> GetAll();
        IEnumerable<ProjectTask> GetByProject(int projectId);
        ProjectTask? GetById(int id);
        ProjectTask Create(ProjectTask task);
        ProjectTask? Update(int id, ProjectTask task);
        ProjectTask? Delete(int id);
    }
}
