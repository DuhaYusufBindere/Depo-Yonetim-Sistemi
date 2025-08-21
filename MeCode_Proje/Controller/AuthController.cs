using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MeCode_Proje.Models;
using MeCode_Proje.Data;
using Microsoft.EntityFrameworkCore;

namespace MeCode_Proje.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AuthController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        // Giriş/Kayıt sayfasını göster
        public IActionResult Login()
        {
            return View();
        }

        // Kullanıcı Kayıt İşlemi
        [HttpPost]
        public async Task<IActionResult> Register(string hesapSifre, string hesapMail, string hesapAd,
            string hesapSoyad, string hesapTelNo, string description, int hesapTur, DateOnly hesapDogumtarihi)
        {
            try
            {
                // Identity User oluştur
                var user = new IdentityUser
                {
                    UserName = hesapMail,
                    Email = hesapMail
                };

                var result = await _userManager.CreateAsync(user, hesapSifre);

                if (result.Succeeded)
                {
                    // Hesap tablosuna ek bilgileri kaydet
                    var hesap = new Hesap
                    {
                        hesapMail = hesapMail,
                        hesapSifre = hesapSifre,
                        hesapAd = hesapAd,
                        hesapSoyad = hesapSoyad,
                        hesapTelno = hesapTelNo ?? "",
                        hesapTur = hesapTur,
                        Description = description ?? "",
                        hesapDogumtarihi = hesapDogumtarihi,
                        hesapAdres = "" // boş değer atandı
                    };

                    _context.Hesap.Add(hesap);
                    await _context.SaveChangesAsync();

                    // Otomatik giriş yap
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    TempData["SuccessMessage"] = "Kayıt başarıyla tamamlandı!";

                    // Kullanıcı tipine göre yönlendir
                    if (hesapTur == 0) // Admin
                        return Redirect("/Admin/Dashboard");
                    else
                        return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["ErrorMessage"] = result.Errors.FirstOrDefault()?.Description ?? "Kayıt başarısız!";
                }
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                TempData["ErrorMessage"] = "Kayıt sırasında bir hata oluştu: " + errorMessage;
            }

            return View("Login");
        }

        // Kullanıcı Giriş İşlemi
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> LoginUser(string hesapMail, string hesapSifre)
        {
            if (string.IsNullOrWhiteSpace(hesapMail) || string.IsNullOrWhiteSpace(hesapSifre))
            {
                TempData["ErrorMessage"] = "Email ve şifre boş olamaz!";
                return View("Login");
            }

            var result = await _signInManager.PasswordSignInAsync(hesapMail, hesapSifre, false, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Email veya şifre hatalı!";
                return View("Login");
            }

            var hesap = await _context.Hesap.FirstOrDefaultAsync(h => h.hesapMail == hesapMail);
            if (hesap == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı!";
                return View("Login");
            }

            // Session set
            HttpContext.Session.SetInt32("UserId", hesap.hesapID);
            HttpContext.Session.SetString("UserEmail", hesap.hesapMail);
            HttpContext.Session.SetString("UserName", hesap.hesapAd + " " + hesap.hesapSoyad);

            // Yönlendirme
            if (hesap.hesapTur == 0)
                return Redirect("/Admin/Dashboard");

            return RedirectToAction("Index", "Home");
        }


        // Çıkış İşlemi
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Başarıyla çıkış yaptınız.";
            return RedirectToAction("Login");
        }
    }
}
    