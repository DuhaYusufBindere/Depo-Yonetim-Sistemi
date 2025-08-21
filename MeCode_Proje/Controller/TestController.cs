using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace MeCode_Proje.Controllers
{
    public class TestController : BaseController
    {
        private readonly IConfiguration _configuration;

        public TestController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult TestConnection()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");
                using MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();

                ViewBag.Message = "🎉 Bağlantı başarılı! MySQL'e bağlandık.";
                ViewBag.Status = "success";
                ViewBag.Database = connection.Database;
                ViewBag.ServerVersion = connection.ServerVersion;
                ViewBag.ConnectionString = connectionString.Replace(_configuration.GetConnectionString("DefaultConnection").Split("Pwd=")[1].Split(";")[0], "****"); // Şifreyi gizle

                connection.Close();
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"❌ Bağlantı hatası: {ex.Message}";
                ViewBag.Status = "error";
            }

            return View();
        }
    }
}