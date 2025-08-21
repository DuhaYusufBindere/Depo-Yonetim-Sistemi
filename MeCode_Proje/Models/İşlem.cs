namespace MeCode_Proje.Models
{
    public class İşlem
    {
        public string işlemID { get; set; }
        public string işlemAciklama { get; set; }
        public DateTime işlemTarihi { get; set; }
        public int işlemAdet {  get; set; }
        public İşlemTipi işlemTipi { get; set; }
        public OnayDurumu onayDurumu { get; set; }
        public string depoID { get; set; }
        public string urunID { get; set;}
        public string hesapID { get; set; }
        public string sirketID { get; set; }
    }

    public enum OnayDurumu
    {
        Beklemede,
        Eeddedildi,
        Onaylandı
    }

    public enum İşlemTipi
    {
        Ekleme,
        Çıkarma
    }
}
