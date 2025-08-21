using MeCode_Proje.Controllers;
using Microsoft.AspNetCore.Mvc;

public class HomeController : BaseController
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Hakkimizda()
    {
        return View();
    }

    public IActionResult Tarihce()
    {
        return View();
    }

    public IActionResult Paketler()
    {
        return View();
    }

    public IActionResult Giriskayit()
    {
        return View();
    }
}
