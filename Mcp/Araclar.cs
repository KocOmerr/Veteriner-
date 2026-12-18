using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using VeterinerUygulamasi.Servisler;
using VeterinerUygulamasi.Models;
namespace VeterinerUygulamasi.Mcp;
[McpServerToolType] public class Araclar(RandevuServisi randevu,VeterinerServisi veteriner,EvcilHayvanServisi hayvan,AsiServisi asi,IHttpContextAccessor erisim){
 string Kimlik()=>erisim.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)??throw new UnauthorizedAccessException();
 [McpServerTool(Name="uygun_saatler"),Description("Seçilen hizmet ve tarihte uygun hekim ve saatler")] public async Task<string> UygunSaatler(int hizmetId,string tarih){Kimlik();if(!DateTime.TryParse(tarih,out var gun))return "Geçersiz tarih";var liste=new List<object>();foreach(var v in await veteriner.AktifVeterinerleriGetirAsync()){var saatler=await randevu.UygunSaatleriGetirAsync(v.Id,hizmetId,gun);if(saatler.Count>0)liste.Add(new{v.Id,v.AdSoyad,saatler});}return JsonSerializer.Serialize(liste);}
 [McpServerTool(Name="asi_takvimi"),Description("Üyenin kendi hayvanının aşı geçmişi")] public async Task<string> AsiTakvimi(int hayvanId){var kimlik=Kimlik();if(await hayvan.GetirAsync(hayvanId,kimlik)==null)return "Hayvan bulunamadı";return JsonSerializer.Serialize((await asi.HayvanAsilariniGetirAsync(hayvanId,kimlik)).Select(a=>new{a.AsiAdi,a.AsiTarihi,a.SonrakiDozTarihi}));}
 [McpServerTool(Name="randevu_olustur"),Description("Üyenin kendi hayvanı için bekleyen randevu oluşturur")] public async Task<string> RandevuOlustur(int hayvanId,int veterinerId,int hizmetId,string tarihSaat){var kimlik=Kimlik();if(!DateTime.TryParse(tarihSaat,out var tarih))return "Geçersiz tarih";var r=new Randevu{EvcilHayvanId=hayvanId,VeterinerId=veterinerId,HizmetId=hizmetId,BaslangicTarihi=tarih};var hata=await randevu.EkleAsync(r,kimlik);return hata??$"Bekleyen randevu oluşturuldu: {r.Id}";}
}