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
[ApiController,Authorize(Roles="Uye,Admin,Veteriner"),Route("api")]
public class ApiController(RandevuServisi servis,VeterinerServisi veteriner,EvcilHayvanServisi hayvan,AsiServisi asi):ControllerBase {
 [HttpGet("veterinerler")] public async Task<IActionResult> Veterinerler()=>Ok((await veteriner.AktifVeterinerleriGetirAsync()).Select(v=>new {v.Id,v.AdSoyad,v.UzmanlikAlani}));
 [HttpGet("uygun-saatler")] public async Task<IActionResult> Saatler(int veterinerId,int hizmetId,DateTime tarih){if(veterinerId<=0||hizmetId<=0||tarih.Date<DateTime.Today)return BadRequest();if(await veteriner.GetirAsync(veterinerId)==null)return NotFound();return Ok(await servis.UygunSaatleriGetirAsync(veterinerId,hizmetId,tarih));}
 [Authorize(Roles="Uye"),HttpGet("asilar/{id:int}")] public async Task<IActionResult> Asilar(int id){var kimlik=User.FindFirstValue(ClaimTypes.NameIdentifier)!;if(await hayvan.GetirAsync(id,kimlik)==null)return NotFound();return Ok((await asi.HayvanAsilariniGetirAsync(id,kimlik)).Select(a=>new {a.AsiAdi,a.AsiTarihi,a.SonrakiDozTarihi}));}
}