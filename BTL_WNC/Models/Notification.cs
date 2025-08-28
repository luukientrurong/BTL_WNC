using System.ComponentModel.DataAnnotations.Schema;

namespace BTL_WNC.Models
{
    [Table("Notification")]
    public class Notification
    {
        public int NotificationID { get; set; }
        public int UserID { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public User User { get; set; }
    }
}
