using BTL_WNC.Models;
using BTL_WNC.Repositories.Interface;
using BTL_WNC.Services.Interface;

namespace BTL_WNC.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task CreateTaskAsync(MyTask task)
        {
            await _taskRepository.CreateTaskAsync(task);
        }

        public Task<bool> DeleteTaskAsync(int taskId)
        {
            return _taskRepository.DeleteTaskAsync(taskId);
        }

        public Task<List<MyTask>> GetTasksByProjectIdAsync(int projectId)
        {
            return _taskRepository.GetTasksByProjectIdAsync(projectId);
        }
        public async Task<MyTask> GetTaskByIdAsync(int taskId)
        {
            return await _taskRepository.GetTaskByIdAsync(taskId);
        }

        public async Task UpdateTaskAsync(MyTask task)
        {
            await _taskRepository.UpdateTaskAsync(task);
        }
    }
}
