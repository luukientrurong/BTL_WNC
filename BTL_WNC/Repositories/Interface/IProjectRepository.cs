using BTL_WNC.Models;

namespace BTL_WNC.Repositories.Interface
{
    public interface IProjectRepository
    {
        //lấy danh sách project của user
        Task<List<MyProject>> GetUserProjectsAsync(int userId);
        //thêm project
        Task AddProjectAsync(MyProject project);
        //add projectMember (ở đây là model)
        Task AddProjectMemberAsync(ProjectMember projectMember);
        //lấy proejct theo id
        Task<MyProject> GetProjectByIdAsync(int userId);
        //lấy người trong project
        Task<List<ProjectMember>> GetProjectMembersAsync(int projectId);
        //lấy role của người nào đó trong project
        Task<string?> GetUserRoleInProjectAsync(int projectId, int userId);
        //thêm người vào project
        Task<bool> AddUserToProjectMemberAsync(int projectId, int userId, string role);
        //xóa người khỏi project
        Task<bool> RemoveUserFromProject(int projectId, int userId);
        // sửa role
        Task<bool> UpdateUserRoleInProject(int projectId, int userId, string newRole);
        //Xóa task của project
        Task<bool> DeleteProjectTasksAsync(int projectId);
        //xóa project
        Task<bool> DeleteProjectAsync(int projectId);

    }
}
