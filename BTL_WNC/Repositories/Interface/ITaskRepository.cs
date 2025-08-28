using BTL_WNC.Models;

namespace BTL_WNC.Repositories.Interface
{
    public interface ITaskRepository
    {
        //lay danh sách task của project
        Task<List<MyTask>> GetTasksByProjectIdAsync(int projectId);
        //tạo task
        public Task CreateTaskAsync(MyTask task);
        //xóa task
        Task<bool> DeleteTaskAsync(int taskId);
        //lấy task theo id
        Task<MyTask> GetTaskByIdAsync(int taskId); 
        //cập nhật task
        Task UpdateTaskAsync(MyTask task);


    }
}
