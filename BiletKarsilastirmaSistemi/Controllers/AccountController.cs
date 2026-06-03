using Microsoft.AspNetCore.Mvc;
using BiletKarsilastirmaSistemi.Models;
using System.Linq;

namespace BiletKarsilastirmaSistemi.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string kullaniciAdi, string sifre)
        {
            var kullanici = Bilgi.Kullanicilar
                .FirstOrDefault(x => x.KullaniciAdi == kullaniciAdi && x.Sifre == sifre);

            if (kullanici != null)
            {
                Bilgi.AktifKullanici = kullanici;
                return RedirectToAction("Index", "Sefer");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Kullanici kullanici)
        {
            kullanici.Id = Bilgi.Kullanicilar.Count + 1;

            Bilgi.Kullanicilar.Add(kullanici);

            return RedirectToAction("Login");
        }

        public IActionResult Cikis()
        {
            Bilgi.AktifKullanici = null;
            return RedirectToAction("Login");
        }
    }
}