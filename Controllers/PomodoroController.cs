using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PomodoroApp.Data;

namespace PomodoroApp.Controllers
{
    public class PomodoroController : Controller
    {
        private readonly AppDbContext _db;
        public PomodoroController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Tasks = await _db.Tasks
                .OrderBy(t => t.IsDone).ThenBy(t => t.Title)
                .ToListAsync();

            var since = DateTime.UtcNow.AddDays(-7);
            ViewBag.LastSessions = await _db.PomodoroSessions
                .Include(p => p.Task)
                .Where(p => p.CompletedAt != null && p.StartedAt >= since && !p.IsBreak)
                .OrderByDescending(p => p.StartedAt)
                .Take(10)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Start(int taskId, int minutes = 25, bool isBreak = false)
        {
            var task = await _db.Tasks.FindAsync(taskId);
            if (task is null) return NotFound();

            var s = new Models.PomodoroSession
            {
                TaskItemId = taskId,
                DurationMinutes = minutes,
                IsBreak = isBreak,
                StartedAt = DateTime.UtcNow
            };
            _db.PomodoroSessions.Add(s);
            await _db.SaveChangesAsync();

            return Json(new { ok = true, sessionId = s.Id });
        }

        [HttpPost]
        public async Task<IActionResult> QuickAddTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return RedirectToAction(nameof(Index));
            _db.Tasks.Add(new PomodoroApp.Models.TaskItem { Title = title });
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Complete(int sessionId)
        {
            var s = await _db.PomodoroSessions.FindAsync(sessionId);
            if (s is null) return NotFound();

            s.CompletedAt ??= DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Json(new { ok = true });
        }
    }
}
