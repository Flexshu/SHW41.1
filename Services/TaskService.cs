using HW41._1.Data;
using HW41._1.Models;
using Microsoft.EntityFrameworkCore;

namespace HW41._1.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ProjectTask> GetAll()
            => _context.Tasks.Include(t => t.Project).ToList();

        public IEnumerable<ProjectTask> GetByProject(int projectId)
            => _context.Tasks.Where(t => t.ProjectId == projectId).ToList();

        public ProjectTask? GetById(int id)
            => _context.Tasks.Include(t => t.Project).FirstOrDefault(t => t.TaskId == id);

        public ProjectTask Create(ProjectTask task)
        {
            _context.Tasks.Add(task);
            _context.SaveChanges();
            return task;
        }

        public ProjectTask? Update(int id, ProjectTask task)
        {
            var existing = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            if (existing == null) return null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.DueDate = task.DueDate;
            existing.OwnerId = task.OwnerId;
            existing.AssignedUserId = task.AssignedUserId;
            _context.SaveChanges();
            return existing;
        }

        public ProjectTask? Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            if (task == null) return null;

            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return task;
        }
    }
}
