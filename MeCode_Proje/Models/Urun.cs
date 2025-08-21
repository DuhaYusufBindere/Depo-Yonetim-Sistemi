namespace MeCode_Proje.Models
{
    public class Urun
    {
        public string urunID { get; set; } = string.Empty;
        public string urunAd { get; set; } = string.Empty;
        public int urunAdet { get; set; } = int.MinValue;
        public int adetUyarı { get; set; }
        public bool uyarı { get; set; } = false;
    }
}
