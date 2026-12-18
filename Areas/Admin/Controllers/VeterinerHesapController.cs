using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;
using VeterinerUygulamasi.Data;
using System.Security.Claims;
namespace VeterinerUygulamasi.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="Admin")] public class VeterinerHesapController(VeritabaniContext db,UserManager<Kullanici> yonetici):Controller {
 [HttpGet] public async Task<IActionResult> Index(int id){var v=await db.Veterinerler.FindAsync(id);return v==null?NotFound():View(v);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Olustur(int id,string eposta,string sifre){var v=await db.Veterinerler.FindAsync(id);if(v==null)return NotFound();if(v.KullaniciId!=null||string.IsNullOrWhiteSpace(eposta)||!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(eposta)||string.IsNullOrWhiteSpace(sifre)||sifre.Length<8){TempData["HataMesaji"]="Geçerli e-posta ve en az 8 karakterli parola gerekli; mevcut hesap tekrar oluşturulamaz.";return RedirectToAction(nameof(Index),new{id});}await using var islem=await db.Database.BeginTransactionAsync();var k=new Kullanici{AdSoyad=v.AdSoyad,Email=eposta,UserName=eposta};var sonuc=await yonetici.CreateAsync(k,sifre);if(sonuc.Succeeded)sonuc=await yonetici.AddToRoleAsync(k,"Veteriner");if(!sonuc.Succeeded){TempData["HataMesaji"]=string.Join("; ",sonuc.Errors.Select(e=>e.Description));return RedirectToAction(nameof(Index),new{id});}v.KullaniciId=k.Id;await db.SaveChangesAsync();await islem.CommitAsync();return RedirectToAction("Index","Veteriner");}}
