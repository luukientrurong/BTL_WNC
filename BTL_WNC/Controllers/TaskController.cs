using Azure.Core;
using BTL_WNC.Data;
using BTL_WNC.Models;
using BTL_WNC.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace BTL_WNC.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;
        private readonly ApplicationDbContext _context;

        public TaskController(ITaskService taskService, IProjectService projectService, ApplicationDbContext context)
        {
            _taskService = taskService;
            _projectService = projectService;
            _context = context;
        }

        //id ở đây là projectId
        public async Task<IActionResult> Index(int id)
        {
            HttpContext.Session.SetInt32("projectId",id);
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null) return RedirectToAction("Login", "Account");
            var role = await _projectService.GetUserRoleInProjectAsync(id, currentUserId.Value);
            ViewBag.Role = role ?? "None";
            ViewBag.CurrentUserId = currentUserId.Value;
            var project = await _projectService.GetProjectById(id);
            ViewBag.ProjectId = id;
            ViewBag.ProjectName = project.ProjectName;
            var tasks = await _taskService.GetTasksByProjectIdAsync(id);
            return View(tasks);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int projectId)
        {
            var users = await _projectService.GetProjectMembersAsync(projectId); 
            ViewBag.ProjectMembers = users;
            ViewBag.ProjectId = projectId;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(MyTask model)
        {
            if (ModelState.ContainsKey("User"))
            {
                ModelState["User"].Errors.Clear();
                ModelState["User"].ValidationState = ModelValidationState.Valid;
            }
            if (ModelState.ContainsKey("Project"))
            {
                ModelState["Project"].Errors.Clear();
                ModelState["Project"].ValidationState = ModelValidationState.Valid;
            }

            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;
                model.CreatedBy = HttpContext.Session.GetInt32("UserId") ?? 1;
                await _taskService.CreateTaskAsync(model);
                var project = await _projectService.GetProjectById(model.ProjectID);
                var notification = new Notification
                {
                    UserID = model.AssignedTo.Value,
                    Message = $"Bạn vừa được giao task {model.TaskName} của dự án \"{project.ProjectName}\"",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Task", new { id = model.ProjectID });
            }

            var users = await _projectService.GetProjectMembersAsync(model.ProjectID);
            ViewBag.ProjectMembers = users;
            ViewBag.ProjectId = model.ProjectID;
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            int? currentProjectId = HttpContext.Session.GetInt32("projectId");
            if (currentProjectId==null)
            {
                return Unauthorized("Not have project");
            }
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null)
            {
                return Unauthorized("User not logged in.");
            }

            var userRole = await _projectService.GetUserRoleInProjectAsync(currentProjectId.Value, currentUserId.Value);
            if (userRole != "Owner" && userRole != "Manager")
            {
                return StatusCode(403, "You do not have permission to delete this task." + "id: " + id + "user" + currentUserId);
            }
            var task = await _taskService.GetTaskByIdAsync(id);
        
            var success = await _taskService.DeleteTaskAsync(id);
          
            if (success)
            {
                try
                {
                    var project = await _projectService.GetProjectById(currentProjectId.Value);
                    var notification = new Notification
                    {
                        UserID = task.AssignedTo.Value,
                        Message = $"Bạn vừa được giải phóng khỏi task {task.TaskName} của dự án \"{project.ProjectName}\"",
                        CreatedAt = DateTime.Now,
                        IsRead = false
                    };
                    _context.Notifications.Add(notification);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi khi lưu thông báo: {ex.Message}");
                    // Vẫn trả về Ok() để giao diện cập nhật, dù thông báo không lưu được
                    return Ok(new { success = true, warning = "Task đã xóa nhưng thông báo không lưu được: " + ex.Message });
                }
                return Ok();
            }

            return NotFound("Task not found.");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] ChangeStatus st)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null)
            {
                return Unauthorized("User not logged in.");
            }

            int? currentProjectId = HttpContext.Session.GetInt32("projectId");
            if (currentProjectId == null)
            {
                return Unauthorized("No project selected.");
            }

            // Lấy task từ repository
            var task = await _taskService.GetTaskByIdAsync(st.taskId);
            if (task == null || task.ProjectID != currentProjectId)
            {
                return NotFound("Task not found or not in this project." + st.taskId +", newstatus: "+ st.status);
            }

            // Lấy vai trò của người dùng trong project
            var userRole = await _projectService.GetUserRoleInProjectAsync(currentProjectId.Value, currentUserId.Value);

            // Kiểm tra quyền
            bool canUpdate = false;
            if (userRole == "Owner")
            {
                canUpdate = true; // Owner có thể cập nhật bất kỳ task nào
            }
            else if (userRole == "Manager")
            {
                canUpdate = task.CreatedBy == currentUserId || task.AssignedTo == currentUserId; // Manager chỉ cập nhật task của họ
            }
            else if (userRole == "Member")
            {
                canUpdate = task.AssignedTo == currentUserId; // Member chỉ cập nhật task được giao
            }

            if (!canUpdate)
            {
                return StatusCode(403, "You do not have permission to update this task's status.");
            }

            // Cập nhật trạng thái
            task.Status = st.status;
            await _taskService.UpdateTaskAsync(task);

            return Ok(new { Status = task.Status }); // Trả về trạng thái mới để frontend cập nhật
        }


        public class ChangeStatus()
        {
            public int taskId { get; set; }
            public string status { get; set; }
        }
    }
}
