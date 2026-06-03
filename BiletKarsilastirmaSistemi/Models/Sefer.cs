namespace BiletKarsilastirmaSistemi.Models
{
    public class Sefer
    {
        public int Id { get; set; }

        public string Kalkis { get; set; }

        public string Varis { get; set; }

        public string Tarih { get; set; }

        public string Saat { get; set; }

        public decimal Fiyat { get; set; }

        public Firma Firma { get; set; }

        public UlasimTipi UlasimTipi { get; set; }
    }
}