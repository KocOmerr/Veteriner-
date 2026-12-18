using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.ViewModels;

namespace VeterinerUygulamasi.Controllers
{
    public class HesapController : Controller
    {
        private readonly UserManager<Kullanici> _kullaniciYoneticisi;
        private readonly SignInManager<Kullanici> _girisYoneticisi;

        public HesapController(
            UserManager<Kullanici> kullaniciYoneticisi,
            SignInManager<Kullanici> girisYoneticisi)
        {
            _kullaniciYoneticisi = kullaniciYoneticisi;
            _girisYoneticisi = girisYoneticisi;
        }

        // Kayit sayfasini acma
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Kayit()
        {
            return View();
        }

        // Kullanici kayit islemi
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = new Kullanici
            {
                AdSoyad = model.AdSoyad,
                UserName = model.Eposta,
                Email = model.Eposta,
                KayitTarihi = DateTime.Now
            };

            var sonuc = await _kullaniciYoneticisi
                .CreateAsync(kullanici, model.Sifre);

            if (sonuc.Succeeded)
            {
                var rolSonucu = await _kullaniciYoneticisi
                    .AddToRoleAsync(kullanici, "Uye");

                if (rolSonucu.Succeeded)
                {
                    return RedirectToAction("Giris");
                }

                await _kullaniciYoneticisi.DeleteAsync(kullanici);

                foreach (var hata in rolSonucu.Errors)
                {
                    ModelState.AddModelError("", hata.Description);
                }

                return View(model);
            }

            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError("", hata.Description);
            }

            return View(model);
        }

        // Giris sayfasini acma
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Giris()
        {
            return View();
        }

        // Kullanici giris islemi
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var kullanici = await _kullaniciYoneticisi
                .FindByEmailAsync(model.Eposta);

            if (kullanici != null)
            {
                var sonuc = await _girisYoneticisi
                    .PasswordSignInAsync(
                        kullanici,
                        model.Sifre,
                        model.BeniHatirla,
                        lockoutOnFailure: true);

                if (sonuc.Succeeded)
                {
                    if (await _kullaniciYoneticisi
                        .IsInRoleAsync(kullanici, "Admin"))
                    {
                        return RedirectToAction(
                            "Index", "Home",
                            new { area = "Admin" });
                    }

                    if (await _kullaniciYoneticisi
                        .IsInRoleAsync(kullanici, "Veteriner"))
                    {
                        return RedirectToAction(
                            "Index", "Home",
                            new { area = "Veteriner" });
                    }

                    return RedirectToAction(
                        "Index", "Home",
                        new { area = "" });
                }

                if (sonuc.IsLockedOut)
                {
                    ModelState.AddModelError("",
                        "Çok fazla başarısız giriş denemesi yaptınız.");

                    return View(model);
                }
            }

            ModelState.AddModelError("",
                "E-posta veya şifre hatalı.");

            return View(model);
        }

        // Kullanici cikis islemi
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await _girisYoneticisi.SignOutAsync();

            return RedirectToAction(
                "Index", "Home",
                new { area = "" });
        }

        // Yetkisiz erisim sayfasi
        [HttpGet]
        [AllowAnonymous]
        public IActionResult YetkisizErisim()
        {
            return View();
        }
    }
}