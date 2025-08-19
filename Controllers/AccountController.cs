using Microsoft.AspNetCore.Mvc;
using PomodoroApp.Data;
using PomodoroApp.Models;
using PomodoroApp.ViewModels;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PomodoroApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kullanıcı adına göre kullanıcıyı bul
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == model.Username);

            // Kullanıcı bulunamadı veya şifre eşleşmedi
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
                return View(model);
            }

            // Kullanıcı bilgilerini session'a kaydet
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);

            // Yönlendirme URL'si varsa oraya, yoksa ana sayfaya yönlendir
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction(nameof(HomeController.Index), "Home");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            // Session'dan kullanıcı bilgilerini temizle
            HttpContext.Session.Clear();

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Kullanıcı adının benzersiz olduğunu kontrol et
                if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("Username", "Bu kullanıcı adı zaten kullanılıyor.");
                    return View(model);
                }

                // Yeni kullanıcı oluştur
                var user = new UserAccount
                {
                    Username = model.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password)
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Kullanıcıyı otomatik olarak giriş yaptır
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);

                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View(model);
        }
    }
}
