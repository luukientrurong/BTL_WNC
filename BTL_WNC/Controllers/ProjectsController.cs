using BTL_WNC.Data;
using BTL_WNC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.CodeAnalysis;
using BTL_WNC.Services.Interface;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace BTL_WNC.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;

        public ProjectsController(IProjectService projectService, ApplicationDbContext context,IUserService userService)
        {
            _projectService = projectService;
            _context = context;
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> MyProjects()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");
            var projects = await _projectService.GetUserProjectsAsync((int)userId);

            return View(projects);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(MyProject model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");
            // Gán UserID của người tạo
            model.CreatedBy = (int)userId;
            await _projectService.CreateProjectAsyncAndProjectMember(model, (int)userId);
            return RedirectToAction("MyProjects");
        }
        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectService.GetProjectById(id);
            if (project == null)
            {
                return NotFound();
            }
            // Chuyển hướng sang DetailTask trong TaskController
            return RedirectToAction("Index", "Task", new { projectId = id });
        }
        public async Task<IActionResult> Members(int id)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            var members = await _projectService.GetProjectMembersAsync(id);
            var role = await _projectService.GetUserRoleInProjectAsync(id, currentUserId.Value);
            ViewBag.Role = role;
            ViewBag.ProjectId = id;
            return View(members);
        }
        [HttpPost]
        public async Task<JsonResult> AddMember([FromBody] AddMemberRequest request)
        {
            // Kiểm tra tính hợp lệ của dữ liệu đầu vào
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            // Thêm thành viên vào dự án
            var success = await _projectService.AddMemberToProjectMembers(request.ProjectId, request.Email, "Member");
            if (!success)
            {
                return Json(new { success = false, message = "Không tìm thấy người dùng với email này." });
            }

            // Lấy thông tin người dùng và dự án
            var user = await _userService.GetUserByEmailAsync(request.Email);
            var project = await _projectService.GetProjectById(request.ProjectId);

            // Tạo thông báo
            var notification = new Notification
            {
                UserID = user.UserID,
                Message = $"Bạn vừa được thêm vào dự án \"{project.ProjectName}\"",
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<JsonResult> RemoveMember([FromBody] RemoveMemberRequest request)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            var currentRole = await _projectService.GetUserRoleInProjectAsync(request.ProjectId, (int)currentUserId);
            var targetRole = await _projectService.GetUserRoleInProjectAsync(request.ProjectId, request.UserId);
            var project = await _projectService.GetProjectById(request.ProjectId);
            if (currentRole == "Owner" && request.UserId != currentUserId)
            {
                await _projectService.RemoveUserFromProject(request.ProjectId, request.UserId);
                var notification = new Notification
                {
                    UserID = request.UserId,
                    Message = $"Bạn vừa bị xóa khỏi dự án \"{project.ProjectName}\"",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            else if (currentRole == "Manager" && targetRole == "Member")
            {
                await _projectService.RemoveUserFromProject(request.ProjectId, request.UserId);
                var notification = new Notification
                {
                    UserID = request.UserId,
                    Message = $"Bạn vừa bị xóa khỏi dự án \"{project.ProjectName}\"",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Bạn không có quyền thực hiện hành động này." });
        }


        [HttpPost]
        public async Task<JsonResult> ChangeRole([FromBody] ChangeRoleRequest request)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            var currentRole = await _projectService.GetUserRoleInProjectAsync(request.ProjectId, (int)currentUserId);
            var project = await _projectService.GetProjectById(request.ProjectId);
            if (currentRole != "Owner")
            {
                return Json(new { success = false, message = "Chỉ Owner có thể thay đổi quyền của người khác." + $"projectid: {request.ProjectId} userid: {request.UserId}" + request.NewRole });
            }

            await _projectService.UpdateUserRoleInProject(request.ProjectId, request.UserId, request.NewRole);
            var notification = new Notification
            {
                UserID = request.UserId,
                Message = $"Bạn vừa được thay đổi role thành {request.NewRole} của dự án \"{project.ProjectName}\"",
                CreatedAt = DateTime.Now,
                IsRead = false
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }


        [HttpPost]
        public async Task<JsonResult> Delete([FromBody] DeleteProjectRequest request)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thực hiện hành động này." });
            }

            var role = await _projectService.GetUserRoleInProjectAsync(request.Id, (int)userId);
            if (role != "Owner")
            {
                return Json(new { success = false, message = "Chỉ chủ sở hữu dự án mới có thể xóa dự án." + " project:"+request.Id +" user: "+userId});
            }
            var listMembers = await _projectService.GetProjectMembersAsync(request.Id);
            var project = await _projectService.GetProjectById(request.Id);
            var success = await _projectService.DeleteProjectAsync(request.Id);
            if (!success)
            {
                return Json(new { success = false, message = "Không tìm thấy dự án hoặc lỗi khi xóa." });
            }
            
            foreach (var member in listMembers) {
                var notification = new Notification
                {
                    UserID = member.UserID,
                    Message = $"Bạn vừa bị xóa khỏi dự án \"{project.ProjectName}\"",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
            }
           

            return Json(new { success = true });
        }
        public class ChangeRoleRequest
        {
            public int ProjectId { get; set; }
            public int UserId { get; set; }
            public string NewRole { get; set; }
        }
        public class RemoveMemberRequest
        {
            public int ProjectId { get; set; }
            public int UserId { get; set; }
        }
        public class AddMemberRequest
        {
            public int ProjectId { get; set; }
            [Required(ErrorMessage = "Email không được để trống")]
            [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
            public string Email { get; set; }
        }
        public class DeleteProjectRequest
        {
            public int Id { get; set; }
        }


    }
}
