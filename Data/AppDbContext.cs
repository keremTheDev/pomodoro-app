using Microsoft.EntityFrameworkCore;
using PomodoroApp.Models;

namespace PomodoroApp.Data
{
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<PomodoroSession> PomodoroSessions => Set<PomodoroSession>();

        public DbSet<UserAccount> Users => Set<UserAccount>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UserAccount> UserAccounts { get; set; }
    }
}
