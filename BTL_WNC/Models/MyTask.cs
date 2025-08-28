using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTL_WNC.Models
{
    [Table("Tasks")]
    public class MyTask
    {
        [Key]
        public int TaskID { get; set; }
        public int ProjectID { get; set; }
        public string TaskName { get; set; } = null!;
        public string Status { get; set; } = "To Do";
        public DateTime? DueDate { get; set; }
        public int? AssignedTo { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        [BindNever]
        [ForeignKey("AssignedTo")]
        public User User { get; set; }
        [BindNever]
        [ForeignKey("ProjectID")]
        public User Project { get; set; }
    }
}
