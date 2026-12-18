using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;
using VeterinerUygulamasi.ViewModels;
using VeterinerModel = VeterinerUygulamasi.Models.Veteriner;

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

        // Veterinerleri listeleme
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var veterinerler =
                await _veterinerServisi.ListeleAsync();

            return View(veterinerler);
        }

        // Veteriner ekleme sayfasi
        [HttpGet]
        public async Task<IActionResult> Ekle()
        {
            var klinik = await _klinikServisi.GetirAsync();

            if (klinik == null)
                return RedirectToAction("Index", "Klinik");

            return View(new VeterinerModel());
        }

        // Yeni veteriner kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(
            [Bind("AdSoyad,UzmanlikAlani,DeneyimYili,Hakkinda,AktifMi")]
            VeterinerModel veteriner)
        {
            ModelState.Remove(nameof(VeterinerModel.Klinik));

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

        // Veteriner guncelleme sayfasi
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(id);

            if (veteriner == null)
                return NotFound();

            return View(veteriner);
        }

        // Veteriner bilgilerini guncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guncelle(
            int id,
            [Bind("Id,AdSoyad,UzmanlikAlani,DeneyimYili,Hakkinda,AktifMi")]
            VeterinerModel veteriner)
        {
            if (id != veteriner.Id)
                return BadRequest();

            ModelState.Remove(nameof(VeterinerModel.Klinik));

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

        // Veteriner silme sayfasi
        [HttpGet]
        public async Task<IActionResult> Sil(int id)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(id);

            if (veteriner == null)
                return NotFound();

            return View(veteriner);
        }

        // Veteriner silme islemi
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

        // Veterinere hizmet atama sayfasi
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

        // Secilen hizmetleri kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetAta(
            int VeterinerId,
            List<int>? SecilenHizmetIdleri)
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

        // Veteriner calisma saatleri sayfasi
        [HttpGet]
        public async Task<IActionResult> Musaitlik(int id)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(id);

            if (veteriner == null)
                return NotFound();

            var musaitlikler =
                await _veterinerServisi.MusaitlikleriGetirAsync(id);

            var model = new VeterinerMusaitlikViewModel
            {
                VeterinerId = veteriner.Id,
                VeterinerAdi = veteriner.AdSoyad,
                Musaitlikler = musaitlikler
            };

            return View(model);
        }

        // Yeni calisma saati ekleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikEkle(
            [Bind("VeterinerId,Gun,BaslangicSaati,BitisSaati")]
            VeterinerMusaitlikViewModel model)
        {
            var veteriner =
                await _veterinerServisi.GetirAsync(model.VeterinerId);

            if (veteriner == null)
                return NotFound();

            if (!ModelState.IsValid ||
                !Enum.IsDefined(model.Gun))
            {
                TempData["HataMesaji"] =
                    "Geçerli bir gün ve saat aralığı giriniz.";

                return RedirectToAction(
                    nameof(Musaitlik),
                    new { id = model.VeterinerId });
            }

            var musaitlik = new VeterinerMusaitlik
            {
                VeterinerId = model.VeterinerId,
                Gun = model.Gun,
                BaslangicSaati = model.BaslangicSaati,
                BitisSaati = model.BitisSaati,
                AktifMi = true
            };

            bool sonuc =
                await _veterinerServisi.MusaitlikEkleAsync(musaitlik);

            if (sonuc)
            {
                TempData["BasariMesaji"] =
                    "Çalışma saatleri başarıyla eklendi.";
            }
            else
            {
                TempData["HataMesaji"] =
                    "Saat aralığı geçersiz, klinik saatleri dışında veya mevcut saatlerle çakışıyor.";
            }

            return RedirectToAction(
                nameof(Musaitlik),
                new { id = model.VeterinerId });
        }

        // Calisma saati silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikSil(
            int id, int veterinerId)
        {
            var musaitlikler =
                await _veterinerServisi.MusaitlikleriGetirAsync(veterinerId);

            if (!musaitlikler.Any(m => m.Id == id))
                return NotFound();

            bool sonuc =
                await _veterinerServisi.MusaitlikSilAsync(id);

            if (sonuc)
            {
                TempData["BasariMesaji"] =
                    "Çalışma saati başarıyla silindi.";
            }
            else
            {
                TempData["HataMesaji"] =
                    "Çalışma saati silinemedi.";
            }

            return RedirectToAction(
                nameof(Musaitlik),
                new { id = veterinerId });
        }
    }
}