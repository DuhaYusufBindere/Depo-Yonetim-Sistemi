namespace MeCode_Proje.Models
{
    public class Depo
    {
        public string DepoID { get; set; }
        public string DepoAciklama { get; set; }
        public string DepoAd { get; set; }
        public int DepoAdres { get; set; }

        // Enum ayrı bir sınıf olarak tanımlanmalı
        public DepoTur DepoTur { get; set; }
    }

    // Enum ayrı olarak tanımlanmalı
    public enum DepoTur
    {
        AçıkHava,
        KapalıHava
    }
}