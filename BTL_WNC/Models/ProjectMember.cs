using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTL_WNC.Models
{
    [Table("ProjectMembers")]
    public class ProjectMember
    {
        public int ProjectID { get; set; } // Không cần [Key]
        public int UserID { get; set; } // Không cần [Key]

        [Required]
        public string Role { get; set; } // Owner, Manager, Member

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        [ForeignKey("ProjectID")]
        public MyProject Project { get; set; }

        [ForeignKey("UserID")]
        public User User { get; set; }
    }
}
