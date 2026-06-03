using Microsoft.AspNetCore.Mvc;
using BiletKarsilastirmaSistemi.Models;
using System.Linq;

namespace BiletKarsilastirmaSistemi.Controllers
{
    public class BiletController : Controller
    {
        public IActionResult BiletAl(int id)
        {
            if (Bilgi.AktifKullanici == null)
                return RedirectToAction("Login", "Account");

            var sefer = Bilgi.Seferler.FirstOrDefault(x => x.Id == id);

            if (sefer != null)
            {
                Bilet bilet = new Bilet
                {
                    Id = Bilgi.Biletler.Count + 1,
                    Kullanici = Bilgi.AktifKullanici,
                    Sefer = sefer
                };

                Bilgi.Biletler.Add(bilet);
            }

            return RedirectToAction("Biletlerim");
        }

        public IActionResult Biletlerim()
        {
            if (Bilgi.AktifKullanici == null)
                return RedirectToAction("Login", "Account");

            var biletler = Bilgi.Biletler
                .Where(x => x.Kullanici.Id == Bilgi.AktifKullanici.Id)
                .ToList();

            return View(biletler);
        }

        public IActionResult IptalEt(int id)
        {
            var bilet = Bilgi.Biletler.FirstOrDefault(x => x.Id == id);

            if (bilet != null)
            {
                Bilgi.Biletler.Remove(bilet);
            }

            return RedirectToAction("Biletlerim");
        }
    }
}