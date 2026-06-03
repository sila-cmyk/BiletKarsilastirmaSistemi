using System.Collections.Generic;

namespace BiletKarsilastirmaSistemi.Models
{
    public static class Bilgi
    {
        public static Kullanici AktifKullanici;

        public static List<Kullanici> Kullanicilar =
            new List<Kullanici>()
            {
                new Kullanici
                {
                    Id = 1,
                    KullaniciAdi = "sila",
                    Sifre = "123"
                }
            };

        public static List<Sefer> Seferler =
            new List<Sefer>()
            {
                new Sefer
                {
                    Id = 1,
                    Kalkis = "Ankara",
                    Varis = "İstanbul",
                    Tarih = "10.06.2026",
                    Saat = "09:00",
                    Fiyat = 750,

                    Firma = new Firma
                    {
                        Id = 1,
                        FirmaAdi = "Pamukkale"
                    },

                    UlasimTipi = new UlasimTipi
                    {
                        Id = 1,
                        TipAdi = "Otobüs"
                    }
                },

                new Sefer
                {
                    Id = 2,
                    Kalkis = "Ankara",
                    Varis = "Eskişehir",
                    Tarih = "11.06.2026",
                    Saat = "13:30",
                    Fiyat = 450,

                    Firma = new Firma
                    {
                        Id = 2,
                        FirmaAdi = "TCDD"
                    },

                    UlasimTipi = new UlasimTipi
                    {
                        Id = 2,
                        TipAdi = "Tren"
                    }
                },

                new Sefer
                {
                    Id = 3,
                    Kalkis = "İstanbul",
                    Varis = "İzmir",
                    Tarih = "12.06.2026",
                    Saat = "18:45",
                    Fiyat = 2200,

                    Firma = new Firma
                    {
                        Id = 3,
                        FirmaAdi = "THY"
                    },

                    UlasimTipi = new UlasimTipi
                    {
                        Id = 3,
                        TipAdi = "Uçak"
                    }
                }
            };

        public static List<Bilet> Biletler =
            new List<Bilet>();
    }
}