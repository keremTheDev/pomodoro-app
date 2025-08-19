using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PomodoroApp.Services;

namespace PomodoroApp.Filters
{
    public class AuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Kullanıcı giriş yapmamışsa, giriş sayfasına yönlendir
            if (!context.HttpContext.IsAuthenticated())
            {
                // İstek yapılan URL'i (returnUrl olarak) sakla
                var returnUrl = context.HttpContext.Request.Path.ToString();
                
                // Giriş sayfasına yönlendir
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}
