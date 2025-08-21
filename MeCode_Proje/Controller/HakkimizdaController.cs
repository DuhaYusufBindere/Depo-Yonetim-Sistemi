using Microsoft.AspNetCore.Mvc;

namespace MeCode_Proje.Controllers
{
    public class HakkimizdaController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 