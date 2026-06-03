namespace BiletKarsilastirmaSistemi.Models
{
    public class Bilet
    {
        public int Id { get; set; }

        public Kullanici Kullanici { get; set; }

        public Sefer Sefer { get; set; }
    }
} 