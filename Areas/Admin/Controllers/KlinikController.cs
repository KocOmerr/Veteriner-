using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;

namespace VeterinerUygulamasi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class KlinikController : Controller
    {
        private readonly KlinikServisi _klinikServisi;

        public KlinikController(KlinikServisi klinikServisi)
        {
            _klinikServisi = klinikServisi;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var klinik = await _klinikServisi.GetirAsync();

            return View(klinik ?? new Klinik());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Klinik klinik)
        {
            if (klinik.AcilisSaati >= klinik.KapanisSaati)
            {
                ModelState.AddModelError(
                    nameof(klinik.KapanisSaati),
                    "Kapanış saati açılış saatinden sonra olmalıdır.");
            }

            if (!ModelState.IsValid)
                return View(klinik);

            await _klinikServisi.KaydetAsync(klinik);

            TempData["BasariMesaji"] =
                "Klinik bilgileri başarıyla kaydedildi.";

            return RedirectToAction(nameof(Index));
        }
    }
}