using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;

namespace VeterinerUygulamasi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HizmetController : Controller
    {
        private readonly HizmetServisi _hizmetServisi;
        private readonly KlinikServisi _klinikServisi;

        public HizmetController(
            HizmetServisi hizmetServisi,
            KlinikServisi klinikServisi)
        {
            _hizmetServisi = hizmetServisi;
            _klinikServisi = klinikServisi;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var hizmetler = await _hizmetServisi.ListeleAsync();

            return View(hizmetler);
        }

        [HttpGet]
        public async Task<IActionResult> Ekle()
        {
            var klinik = await _klinikServisi.GetirAsync();

            if (klinik == null)
                return RedirectToAction("Index", "Klinik");

            return View(new Hizmet());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(
            [Bind("HizmetAdi,Aciklama,Sure,Ucret,AktifMi")]
            Hizmet hizmet)
        {
            ModelState.Remove(nameof(Hizmet.Klinik));

            var klinik = await _klinikServisi.GetirAsync();

            if (klinik == null)
                return RedirectToAction("Index", "Klinik");

            hizmet.KlinikId = klinik.Id;

            if (!ModelState.IsValid)
                return View(hizmet);

            await _hizmetServisi.EkleAsync(hizmet);

            TempData["BasariMesaji"] =
                "Hizmet başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var hizmet = await _hizmetServisi.GetirAsync(id);

            if (hizmet == null)
                return NotFound();

            return View(hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle(
            int id,
            [Bind("Id,HizmetAdi,Aciklama,Sure,Ucret,AktifMi")]
            Hizmet hizmet)
        {
            if (id != hizmet.Id)
                return BadRequest();

            ModelState.Remove(nameof(Hizmet.Klinik));

            if (!ModelState.IsValid)
                return View(hizmet);

            bool sonuc = await _hizmetServisi.GuncelleAsync(hizmet);

            if (!sonuc)
                return NotFound();

            TempData["BasariMesaji"] =
                "Hizmet başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sil(int id)
        {
            var hizmet = await _hizmetServisi.GetirAsync(id);

            if (hizmet == null)
                return NotFound();

            return View(hizmet);
        }

        [HttpPost]
        [ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla(int id)
        {
            bool sonuc = await _hizmetServisi.SilAsync(id);

            if (sonuc)
            {
                TempData["BasariMesaji"] =
                    "Hizmet başarıyla silindi.";
            }
            else
            {
                TempData["HataMesaji"] =
                    "Hizmet bulunamadı veya randevu kaydı bulunduğu için silinemedi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}