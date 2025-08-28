using BTL_WNC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace BTL_WNC.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotificationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            int? userId = HttpContext.Session.GetInt32("UserId"); // Sửa "UserID" thành "UserId" cho nhất quán
            if (userId == null)
            {
                return Json(new List<object>());
            }

            var notifications = await _context.Notifications
                .Where(n => n.UserID == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    n.NotificationID,
                    n.Message,
                    n.CreatedAt
                })
                .ToListAsync();

            return Json(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var noti = await _context.Notifications.FindAsync(id);
            if (noti == null)
            {
                return NotFound();
            }

            noti.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
