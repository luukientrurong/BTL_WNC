using BTL_WNC.Data;
using BTL_WNC.Models;
using BTL_WNC.Repositories;
using BTL_WNC.Repositories.Interface;
using BTL_WNC.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace BTL_WNC.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;
        private readonly ApplicationDbContext _context;
        public ProjectService(IProjectRepository projectRepository, IUserRepository userRepository, ApplicationDbContext context)
        {
            _projectRepository = projectRepository;
            _userRepository = userRepository;
            _context = context;
        }

        public async Task<List<MyProject>> GetUserProjectsAsync(int userId)
        {
            var projects = await _projectRepository.GetUserProjectsAsync(userId);

            if (projects == null || projects.Count == 0)
            {
                return (new List<MyProject>());
            }

            return projects;
        }
        // Tạo dự án mới
        public async Task<MyProject> CreateProjectAsyncAndProjectMember(MyProject model, int userId)
        {
            // Gán UserID của người tạo
            model.CreatedBy = userId;


            await _projectRepository.AddProjectAsync(model);

            // Thêm vào bảng ProjectMembers
            var projectMember = new ProjectMember
            {
                ProjectID = model.ProjectID,
                UserID = userId,
                Role = "Owner" 
            };
            await _projectRepository.AddProjectMemberAsync(projectMember);

            return model;
        }

        public async Task<MyProject> GetProjectById(int projectId)
        {
            return await _projectRepository.GetProjectByIdAsync(projectId);
        }

        public async Task<List<ProjectMember>> GetProjectMembersAsync(int projectId)
        {
            return await _projectRepository.GetProjectMembersAsync(projectId);
        }

        public async Task<bool> AddMemberToProjectMembers(int projectId, string email,string role)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
            {
                return false;
            }
            await _projectRepository.AddUserToProjectMemberAsync(projectId, user.UserID,role);
            return true;
        }


        public async Task<string?> GetUserRoleInProjectAsync(int projectId, int userId)
        {
            return await _projectRepository.GetUserRoleInProjectAsync(projectId, userId);
        }

        public async Task<bool> RemoveUserFromProject(int projectId, int userId)
        {
            return await _projectRepository.RemoveUserFromProject(projectId, userId);
        }

        public async Task<bool> UpdateUserRoleInProject(int projectId, int userId, string newRole)
        {
            return await _projectRepository.UpdateUserRoleInProject(projectId, userId, newRole);
        }
        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            var project = await _projectRepository.GetProjectByIdAsync(projectId);
            if (project == null)
            {
                return false;
            }

            // Xóa các thành viên dự án liên quan
            var projectMembers = await _projectRepository.GetProjectMembersAsync(projectId);
            foreach (var member in projectMembers)
            {
                await _projectRepository.RemoveUserFromProject(projectId, member.UserID);
            }

            // Xóa các nhiệm vụ liên quan
            await _projectRepository.DeleteProjectTasksAsync(projectId);

            // Xóa dự án
            await _projectRepository.DeleteProjectAsync(projectId);

            return true;
        }
    }
}
