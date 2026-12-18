using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;
using VeterinerUygulamasi.Data;
using System.Security.Claims;
namespace VeterinerUygulamasi.Controllers;
[Authorize(Roles="Uye")]
public class HayvanController(EvcilHayvanServisi servis, AsiServisi asi) : Controller {
 string Kimlik => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 public async Task<IActionResult> Index()=>View(await servis.KullaniciHayvanlariniGetirAsync(Kimlik));
 [HttpGet] public IActionResult Ekle()=>View("Form",new EvcilHayvan{DogumTarihi=DateTime.Today});
 [HttpGet] public async Task<IActionResult> Guncelle(int id){var h=await servis.GetirAsync(id,Kimlik);return h==null?NotFound():View("Form",h);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Kaydet([Bind("Id,HayvanAdi,Tur,Irk,DogumTarihi,Kilo,Cinsiyet")] EvcilHayvan h){
 ModelState.Remove("Kullanici");ModelState.Remove("KullaniciId");
 if(h.DogumTarihi>DateTime.Today)ModelState.AddModelError("DogumTarihi","Gelecek tarih olamaz.");
 if(!ModelState.IsValid)return View("Form",h);
 if(h.Id==0)await servis.EkleAsync(h,Kimlik);else if(!await servis.GuncelleAsync(h,Kimlik))return NotFound();return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Sil(int id){if(!await servis.SilAsync(id,Kimlik))TempData["HataMesaji"]="Kayıt silinemedi; geçmiş kayıtları olabilir.";return RedirectToAction(nameof(Index));}
 public async Task<IActionResult> Asilar(int id){if(await servis.GetirAsync(id,Kimlik)==null)return NotFound();return View(await asi.HayvanAsilariniGetirAsync(id,Kimlik));}
}