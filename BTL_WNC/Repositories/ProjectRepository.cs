using BTL_WNC.Data;
using BTL_WNC.Models;
using BTL_WNC.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace BTL_WNC.Repositories
{
    public class ProjectRepository:IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<MyProject>> GetUserProjectsAsync(int userId)
        {
            return await _context.Projects
                .Where(p => p.CreatedBy == userId || _context.ProjectMembers
                    .Any(pm => pm.ProjectID == p.ProjectID && pm.UserID == userId))
                .ToListAsync();
        }

        public async Task AddProjectAsync(MyProject project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
        }

        public async Task AddProjectMemberAsync(ProjectMember projectMember)
        {
            _context.ProjectMembers.Add(projectMember);
            await _context.SaveChangesAsync();
        }
        public async Task<MyProject> GetProjectByIdAsync(int id)
        {
            return _context.Projects.FirstOrDefault(p => p.ProjectID == id);
        }

        public async Task<List<ProjectMember>> GetProjectMembersAsync(int projectId)
        {
            return await _context.ProjectMembers.Include(pm => pm.User )
                .Where(pm => pm.ProjectID==projectId)
                .ToListAsync();
        }

        public async Task<bool> AddUserToProjectMemberAsync(int projectId, int userId, string role)
        {
            var exists = await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectID == projectId && pm.UserID == userId);
            if (exists) return false;

            var newMember = new ProjectMember
            {
                ProjectID = projectId,
                UserID = userId,
                Role = role
            };

            _context.ProjectMembers.Add(newMember);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> GetUserRoleInProjectAsync(int projectId, int userId)
        {
            var member = await _context.ProjectMembers
                .FirstOrDefaultAsync(pm => pm.ProjectID == projectId && pm.UserID == userId);
            return member?.Role;
        }

        public async Task<bool> RemoveUserFromProject(int projectId, int userId)
        {
            var member = await _context.ProjectMembers.FirstOrDefaultAsync(m => m.UserID == userId && m.ProjectID==projectId);
            if (member == null) 
                return false;
            _context.ProjectMembers.Remove(member);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> UpdateUserRoleInProject(int projectId, int userId, string newRole)
        {
            var member = await _context.ProjectMembers.FirstOrDefaultAsync(m => m.ProjectID == projectId && m.UserID == userId);
            if (member == null) return false;
            member.Role = newRole;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteProjectTasksAsync(int projectId)
        {
            var tasks = await _context.Tasks.Where(t => t.ProjectID == projectId).ToListAsync();
            if (!tasks.Any())
            {
                return true;
            }

            _context.Tasks.RemoveRange(tasks);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectID == projectId);
            if (project == null)
            {
                return false;
            }

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
