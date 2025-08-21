using MySql.Data.Types;

namespace MeCode_Proje.Models
{
    public class Hesap
    {
        public int hesapID { get; set; }
        public string hesapSifre { get; set; }
        public string hesapAd { get; set; }
        public string hesapSoyad { get; set; }
        public string? hesapAdres { get; set; }
        public DateOnly hesapDogumtarihi { get; set; }
        public string hesapMail { get; set; }
        public string hesapTelno {  get; set; }
        public int hesapTur { get; set; }
        public string Description { get; set; }
    }
}
