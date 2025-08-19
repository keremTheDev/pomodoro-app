using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PomodoroApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsDone { get; set; }
        public int? TargetPomodoros { get; set; }  // optional hedef

        // Kullanıcı ilişkisi
        public int? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public UserAccount? User { get; set; }
    }
}
