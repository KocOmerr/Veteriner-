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
[Authorize(Roles="Admin,Veteriner")]
public class AsiController(AsiServisi servis,VeritabaniContext db):Controller {
 string Kimlik=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 bool Admin=>User.IsInRole("Admin");
 async Task<bool> Yetki(int hayvanId,int veterinerId)=>Admin||await db.Randevular.AnyAsync(r=>r.EvcilHayvanId==hayvanId&&r.VeterinerId==veterinerId&&r.Veteriner.KullaniciId==Kimlik&&r.Durum==RandevuDurumu.Tamamlandi);
 public async Task<IActionResult> Index()=>View((await servis.ListeleAsync()).Where(a=>Admin||a.Veteriner.KullaniciId==Kimlik).ToList());
 async Task Secenekler(AsiKaydi a){ViewBag.Hayvanlar=new SelectList(await db.EvcilHayvanlar.Where(h=>Admin||db.Randevular.Any(r=>r.EvcilHayvanId==h.Id&&r.Veteriner.KullaniciId==Kimlik&&r.Durum==RandevuDurumu.Tamamlandi)).ToListAsync(),"Id","HayvanAdi",a.EvcilHayvanId);ViewBag.Veterinerler=new SelectList(await db.Veterinerler.Where(v=>Admin||v.KullaniciId==Kimlik).ToListAsync(),"Id","AdSoyad",a.VeterinerId);}
 [HttpGet] public async Task<IActionResult> Ekle(){var a=new AsiKaydi{AsiTarihi=DateTime.Today};await Secenekler(a);return View("Form",a);}
 [HttpGet] public async Task<IActionResult> Guncelle(int id){var a=await servis.GetirAsync(id);if(a==null||!await Yetki(a.EvcilHayvanId,a.VeterinerId))return NotFound();await Secenekler(a);return View("Form",a);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Kaydet([Bind("Id,AsiAdi,AsiTarihi,SonrakiDozTarihi,Aciklama,EvcilHayvanId,VeterinerId")] AsiKaydi a){ModelState.Remove("EvcilHayvan");ModelState.Remove("Veteriner");if(a.Id!=0){var eski=await servis.GetirAsync(a.Id);if(eski==null||!await Yetki(eski.EvcilHayvanId,eski.VeterinerId))return NotFound();a.EvcilHayvanId=eski.EvcilHayvanId;a.VeterinerId=eski.VeterinerId;}if(!await Yetki(a.EvcilHayvanId,a.VeterinerId))return Forbid();if(a.AsiTarihi>DateTime.Today)ModelState.AddModelError("AsiTarihi","Gelecek tarih olamaz.");if(ModelState.IsValid){if(a.Id==0?await servis.EkleAsync(a):await servis.GuncelleAsync(a))return RedirectToAction(nameof(Index));ModelState.AddModelError("","Aşı bilgileri geçersiz.");}await Secenekler(a);return View("Form",a);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Sil(int id){var a=await servis.GetirAsync(id);if(a==null||!await Yetki(a.EvcilHayvanId,a.VeterinerId))return NotFound();await servis.SilAsync(id);return RedirectToAction(nameof(Index));}
}