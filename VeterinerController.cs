using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;
using VeterinerUygulamasi.ViewModels;

namespace VeterinerUygulamasi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VeterinerController : Controller
    {
        private readonly VeterinerServisi _veterinerServisi;
        private readonly KlinikServisi _klinikServisi;
        private readonly HizmetServisi _hizmetServisi;

        public VeterinerController(
            VeterinerServisi veterinerServisi,
            KlinikServisi klinikServisi,
            HizmetServisi hizmetServisi)
        {
            _veterinerServisi = veterinerServisi;
            _klinikServisi = klinikServisi;
            _hizmetServisi = hizmetServisi;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var veterinerler =
                await _veterinerServisi.ListeleAsync();

            return View(veterinerler);
        }

        [HttpGet]
        public async Task<IActionResult> Ekle()
        {
            var klinik = await _klinikServisi.GetirAsync();

            if (klinik == null)
                return RedirectToAction("Index", "Klinik");

            return View(new Veteriner());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(
            [Bind("AdSoyad,UzmanlikAlani,DeneyimYili,Hakkinda,AktifMi")]
            Veteriner veteriner)
        {
            ModelState.Remove(nameof(Veteriner.Klinik));

            var klinik = await _klinikServisi.GetirAsync();

            if (klinik == null)
                return RedirectToAction("Index", "Klinik");

            veteriner.KlinikId = klinik.Id;

            if (!ModelState.IsValid)
                return View(veteriner);

            await _veterinerServisi.EkleAsync(veteriner);

            TempData["BasariMesaji"] =
                "Veteriner başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(id);

            if (veteriner == null)
                return NotFound();

            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle(
            int id,
            [Bind("Id,AdSoyad,UzmanlikAlani,DeneyimYili,Hakkinda,AktifMi")]
            Veteriner veteriner)
        {
            if (id != veteriner.Id)
                return BadRequest();

            ModelState.Remove(nameof(Veteriner.Klinik));

            var mevcutVeteriner =
                await _veterinerServisi.GetirAsync(id);

            if (mevcutVeteriner == null)
                return NotFound();

            veteriner.FotografYolu =
                mevcutVeteriner.FotografYolu;

            if (!ModelState.IsValid)
                return View(veteriner);

            bool sonuc =
                await _veterinerServisi.GuncelleAsync(veteriner);

            if (!sonuc)
                return NotFound();

            TempData["BasariMesaji"] =
                "Veteriner bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sil(int id)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(id);

            if (veteriner == null)
                return NotFound();

            return View(veteriner);
        }

        [HttpPost]
        [ActionName("Sil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla(int id)
        {
            bool sonuc =
                await _veterinerServisi.SilAsync(id);

            if (sonuc)
            {
                TempData["BasariMesaji"] =
                    "Veteriner başarıyla silindi.";
            }
            else
            {
                TempData["HataMesaji"] =
                    "Veteriner bulunamadı veya geçmiş kayıtları nedeniyle silinemedi.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Veterinere hizmet atama sayfası
        [HttpGet]
        public async Task<IActionResult> HizmetAta(int id)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(id);

            if (veteriner == null)
                return NotFound();

            var hizmetler =
                await _hizmetServisi.ListeleAsync();

            var atananHizmetler =
                await _veterinerServisi.HizmetleriGetirAsync(id);

            var model = new VeterinerHizmetViewModel
            {
                VeterinerId = veteriner.Id,

                VeterinerAdi = veteriner.AdSoyad,

                Hizmetler = hizmetler
                    .Where(h => h.KlinikId == veteriner.KlinikId)
                    .ToList(),

                SecilenHizmetIdleri = atananHizmetler
                    .Select(h => h.Id)
                    .ToList()
            };

            return View(model);
        }

        // Seçilen hizmetleri kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetAta(
            int VeterinerId,
            List<int> SecilenHizmetIdleri)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var veteriner =
                await _veterinerServisi.GetirAsync(VeterinerId);

            if (veteriner == null)
                return NotFound();

            bool sonuc =
                await _veterinerServisi.HizmetleriGuncelleAsync(
                    VeterinerId,
                    SecilenHizmetIdleri ?? new List<int>());

            if (sonuc)
            {
                TempData["BasariMesaji"] =
                    "Veteriner hizmetleri başarıyla güncellendi.";
            }
            else
            {
                TempData["HataMesaji"] =
                    "Hizmet atama işlemi başarısız oldu.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}