using Microsoft.EntityFrameworkCore;
using PomodoroApp.Data;
using PomodoroApp.Models;          // UserAccount için
using BCrypt.Net;                  // BCrypt kullanıyorsan bu lazım (BCrypt.Net-Next paketi)
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext (SQLite)
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    // appsettings.json ? ConnectionStrings:Default
    var cs = builder.Configuration.GetConnectionString("Default");
    // istersen sabit yol kullan:
    // var dbPath = Path.Combine(builder.Environment.ContentRootPath, "pomodoro.db");
    // cs = $"Data Source={dbPath}";
    opt.UseSqlite(cs);
});

// Session (basit login i�in �art)
builder.Services.AddSession(o =>
{
    o.Cookie.Name = ".Pomodoro.Sess";
    o.IdleTimeout = TimeSpan.FromHours(8);
    o.Cookie.HttpOnly = true;
});

var app = builder.Build();

/// --------------------------
/// DB MIGRATE + SEED (admin)
/// --------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // 1) Migration'lar� uygula
    db.Database.Migrate();

    // 2) �lk kullan�c� yoksa admin seed et
    if (!db.Users.Any())
    {
        var admin = new UserAccount
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234") // ilk giri�ten sonra de�i�tir
        };
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

// HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();        // <<< Session, Authorization'dan �NCE gelsin
// app.UseAuthentication();  // Identity kullanm�yoruz
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
