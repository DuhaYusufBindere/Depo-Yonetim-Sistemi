using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MeCode_Proje.Controllers
{
    public class BaseController : Controller
    {
        // Session kontrolü için override edilebilir method
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Auth controller için session kontrolü yapma
            if (context.Controller.GetType().Name != "AuthController")
            {
                // HomeController ve diğer herkese açık controller'lar için session kontrolü yapma
                var controllerName = context.Controller.GetType().Name;
                var publicControllers = new[] { "HomeController", "HakkimizdaController", "TarihceController", "PaketlerController" };

                if (!publicControllers.Contains(controllerName))
                {
                    var userId = HttpContext.Session.GetInt32("UserId");
                    if (userId == null)
                    {
                        context.Result = RedirectToAction("Login", "Auth");
                        return;
                    }
                }
            }
            base.OnActionExecuting(context);
        }

        // Kullanıcı bilgilerini almak için yardımcı methodlar
        protected int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        protected string GetUserName()
        {
            return HttpContext.Session.GetString("UserName") ?? "";
        }

        protected string GetUserEmail()
        {
            return HttpContext.Session.GetString("UserEmail") ?? "";
        }

        protected int? GetUserType()
        {
            return HttpContext.Session.GetInt32("UserType");
        }

        protected bool IsAdmin()
        {
            return GetUserType() == 0;
        }

        protected bool IsLoggedIn()
        {
            return GetUserId().HasValue;
        }
    }
}