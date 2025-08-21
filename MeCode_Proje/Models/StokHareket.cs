namespace MeCode_Proje.Models
{
    public class StokHareket
    {
        public int hareketID { get; set; }
        public DateTime hareketTarih { get; set; }
        public string urunID { get; set; }
        public string urunAd {  get; set; }
        public int oncekiAdet { get; set; }
        public int sonrakiAdet { get; set; }
        public HareketTipi hareketTipi { get; set; }
        public string depoID { get; set; }
        public string hesapID { get; set; }
    }
    public enum HareketTipi 
    {
        Ekleme,
        Çıkarma
    }
}
