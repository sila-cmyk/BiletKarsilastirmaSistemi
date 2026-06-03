

using Microsoft.AspNetCore.Mvc;
using BiletKarsilastirmaSistemi.Models;
using System.Linq;

namespace BiletKarsilastirmaSistemi.Controllers
{
    public class SeferController : Controller
    {
        public IActionResult Index()
        {
            if (Bilgi.AktifKullanici == null)
                return RedirectToAction("Login", "Account");

            return View(Bilgi.Seferler);
        }

        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Sefer sefer, string firmaAdi, string ulasimTipi)
        {
            sefer.Id = Bilgi.Seferler.Count + 1;

            sefer.Firma = new Firma
            {
                Id = sefer.Id,
                FirmaAdi = firmaAdi
            };

            sefer.UlasimTipi = new UlasimTipi
            {
                Id = sefer.Id,
                TipAdi = ulasimTipi
            };

            Bilgi.Seferler.Add(sefer);

            return RedirectToAction("Index");
        }

        public IActionResult Guncelle(int id)
        {
            var sefer = Bilgi.Seferler.FirstOrDefault(x => x.Id == id);

            if (sefer == null)
                return RedirectToAction("Index");

            return View(sefer);
        }

        [HttpPost]
        public IActionResult Guncelle(Sefer yeniSefer, string firmaAdi, string ulasimTipi)
        {
            var sefer = Bilgi.Seferler.FirstOrDefault(x => x.Id == yeniSefer.Id);

            if (sefer != null)
            {
                sefer.Kalkis = yeniSefer.Kalkis;
                sefer.Varis = yeniSefer.Varis;
                sefer.Tarih = yeniSefer.Tarih;
                sefer.Saat = yeniSefer.Saat;
                sefer.Fiyat = yeniSefer.Fiyat;

                sefer.Firma.FirmaAdi = firmaAdi;
                sefer.UlasimTipi.TipAdi = ulasimTipi;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            var sefer = Bilgi.Seferler.FirstOrDefault(x => x.Id == id);

            if (sefer != null)
            {
                Bilgi.Seferler.Remove(sefer);
            }

            return RedirectToAction("Index");
        }
    }
}