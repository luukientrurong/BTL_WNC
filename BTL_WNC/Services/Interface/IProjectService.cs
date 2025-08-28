using BTL_WNC.Models;

namespace BTL_WNC.Services.Interface
{
    public interface IProjectService
    {
        Task<List<MyProject>> GetUserProjectsAsync(int userId);
        Task<MyProject> CreateProjectAsyncAndProjectMember(MyProject model, int userId);
        Task<MyProject> GetProjectById(int projectId);
        Task<List<ProjectMember>> GetProjectMembersAsync(int projectId);
        Task<bool> AddMemberToProjectMembers(int projectId, String email, string role);
        Task<string?> GetUserRoleInProjectAsync(int projectId, int userId);
        Task<bool> RemoveUserFromProject(int projectId, int userId);
        Task<bool> UpdateUserRoleInProject(int projectId, int userId, string newRole);
        Task<bool> DeleteProjectAsync(int projectId);

    }
}
