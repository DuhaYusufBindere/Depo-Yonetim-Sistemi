using MeCode_Proje.Controllers;
using Microsoft.AspNetCore.Mvc;

public class PaketlerController : BaseController
{
    public IActionResult Index()
    {
        return View();
    }
}