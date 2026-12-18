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
using VeterinerUygulamasi.ViewModels;
[Authorize(Roles="Uye,Admin,Veteriner")]
public class RandevuController(RandevuServisi servis, EvcilHayvanServisi hayvan, VeterinerServisi veteriner, HizmetServisi hizmet) : Controller {
 string Kimlik=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 public async Task<IActionResult> Index()=>View(User.IsInRole("Admin")?await servis.ListeleAsync():User.IsInRole("Veteriner")?await servis.VeterinerRandevulariAsync(Kimlik):await servis.KullaniciRandevulariAsync(Kimlik));
 async Task Secenekler(RandevuForm m){ViewBag.Hayvanlar=new SelectList(await hayvan.KullaniciHayvanlariniGetirAsync(Kimlik),"Id","HayvanAdi",m.EvcilHayvanId);ViewBag.Veterinerler=new SelectList(await veteriner.AktifVeterinerleriGetirAsync(),"Id","AdSoyad",m.VeterinerId);ViewBag.Hizmetler=new SelectList(await hizmet.AktifHizmetleriGetirAsync(),"Id","HizmetAdi",m.HizmetId);}
 [Authorize(Roles="Uye"),HttpGet] public async Task<IActionResult> Ekle(){var m=new RandevuForm();await Secenekler(m);return View("Form",m);}
 [Authorize(Roles="Uye"),HttpGet] public async Task<IActionResult> Guncelle(int id){var r=await servis.GetirAsync(id);if(r==null||r.EvcilHayvan.KullaniciId!=Kimlik||r.Durum!=RandevuDurumu.Bekliyor)return NotFound();var m=new RandevuForm{Id=r.Id,EvcilHayvanId=r.EvcilHayvanId,VeterinerId=r.VeterinerId,HizmetId=r.HizmetId,BaslangicTarihi=r.BaslangicTarihi,HayvanSahibiNotu=r.HayvanSahibiNotu};await Secenekler(m);return View("Form",m);}
 [Authorize(Roles="Uye"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Kaydet(RandevuForm m){if(ModelState.IsValid){var r=new Randevu{Id=m.Id,EvcilHayvanId=m.EvcilHayvanId,VeterinerId=m.VeterinerId,HizmetId=m.HizmetId,BaslangicTarihi=m.BaslangicTarihi,HayvanSahibiNotu=m.HayvanSahibiNotu};var hata=m.Id==0?await servis.EkleAsync(r,Kimlik):await servis.GuncelleAsync(r,Kimlik);if(hata==null)return RedirectToAction(nameof(Index));ModelState.AddModelError("",hata);}await Secenekler(m);return View("Form",m);}
 [Authorize(Roles="Uye"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Iptal(int id){if(!await servis.IptalEtAsync(id,Kimlik))TempData["HataMesaji"]="İptal edilemedi.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Admin,Veteriner"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Durum(int id,RandevuDurumu durum){if(!await servis.DurumGuncelleAsync(id,durum,Kimlik,User.IsInRole("Admin")))TempData["HataMesaji"]="Durum değiştirilemedi.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Veteriner"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Tamamla(int id,string muayeneNotu){if(!await servis.MuayeneTamamlaAsync(id,muayeneNotu,Kimlik))TempData["HataMesaji"]="Muayene tamamlanamadı.";return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Admin"),HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Sil(int id){if(!await servis.SilAsync(id))TempData["HataMesaji"]="Yalnız iptal veya reddedilen kayıtlar silinebilir.";return RedirectToAction(nameof(Index));}
}