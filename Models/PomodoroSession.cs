using System.ComponentModel.DataAnnotations.Schema;

namespace PomodoroApp.Models
{
    public class PomodoroSession
    {
        public int Id { get; set; }

        public int TaskItemId { get; set; }
        [ForeignKey(nameof(TaskItemId))]
        public TaskItem? Task { get; set; }

        public int DurationMinutes { get; set; } = 25;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public bool IsBreak { get; set; } = false;
    }
}
