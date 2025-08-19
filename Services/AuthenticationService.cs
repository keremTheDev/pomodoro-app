using Microsoft.AspNetCore.Http;
using System;

namespace PomodoroApp.Services
{
    public static class AuthenticationService
    {
        // Kullanıcının oturum açıp açmadığını kontrol et
        public static bool IsAuthenticated(this HttpContext context)
        {
            return context.Session.GetInt32("UserId").HasValue;
        }

        // Mevcut kullanıcının ID'sini al
        public static int? GetCurrentUserId(this HttpContext context)
        {
            return context.Session.GetInt32("UserId");
        }

        // Mevcut kullanıcının adını al
        public static string GetCurrentUsername(this HttpContext context)
        {
            return context.Session.GetString("Username") ?? "";
        }
    }
}
