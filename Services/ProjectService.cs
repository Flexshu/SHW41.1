using HW41._1.Data;
using HW41._1.Models;
using Microsoft.EntityFrameworkCore;

namespace HW41._1.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Project> GetAll()
            => _context.Projects.Include(p => p.Tasks).ToList();

        public Project? GetById(int id)
            => _context.Projects.Include(p => p.Tasks).FirstOrDefault(p => p.ProjectId == id);

        public Project Create(Project project)
        {
            project.CreatedAt = DateTime.UtcNow;
            _context.Projects.Add(project);
            _context.SaveChanges();
            return project;
        }

        public Project? Update(int id, Project project)
        {
            var existing = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (existing == null) return null;

            existing.Name = project.Name;
            existing.Description = project.Description;
            existing.UpdatedAt = DateTime.UtcNow;
            _context.SaveChanges();
            return existing;
        }

        public Project? Delete(int id)
        {
            var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (project == null) return null;

            _context.Projects.Remove(project);
            _context.SaveChanges();
            return project;
        }
    }
}
