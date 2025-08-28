using BTL_WNC.Data;
using BTL_WNC.Models;
using BTL_WNC.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace BTL_WNC.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateTaskAsync(MyTask task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<MyTask>> GetTasksByProjectIdAsync(int projectId)
        {
            var tasks = new List<MyTask>();
            tasks = await _context.Tasks.Include(t => t.User).Where(t => t.ProjectID == projectId).ToListAsync();
            return tasks;
        }
        public async Task<MyTask> GetTaskByIdAsync(int taskId)
        {
            return await _context.Tasks
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TaskID == taskId);
        }

        public async Task UpdateTaskAsync(MyTask task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }
    }
}
