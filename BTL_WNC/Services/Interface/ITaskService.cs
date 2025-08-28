using BTL_WNC.Models;

namespace BTL_WNC.Services.Interface
{
    public interface ITaskService
    {
        Task<List<MyTask>> GetTasksByProjectIdAsync(int projectId);
        public Task CreateTaskAsync(MyTask task);
        Task<bool> DeleteTaskAsync(int taskId);
        Task<MyTask> GetTaskByIdAsync(int taskId);
        Task UpdateTaskAsync(MyTask task); 

    }
}
