using HW41._1.Models;

namespace HW41._1.Services
{
    public interface IProjectService
    {
        IEnumerable<Project> GetAll();
        Project? GetById(int id);
        Project Create(Project project);
        Project? Update(int id, Project project);
        Project? Delete(int id);
    }
}
