using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;

namespace VeterinerUygulamasi.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly VeritabaniContext _context;

        public HomeController(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.VeterinerSayisi =
                await _context.Veterinerler.CountAsync();

            ViewBag.HizmetSayisi =
                await _context.Hizmetler.CountAsync();

            ViewBag.HayvanSayisi =
                await _context.EvcilHayvanlar.CountAsync();

            ViewBag.RandevuSayisi =
                await _context.Randevular.CountAsync();

            ViewBag.KullaniciSayisi =
                await _context.Users.CountAsync();

            return View();
        }
    }
}
