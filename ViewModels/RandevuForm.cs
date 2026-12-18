using System.ComponentModel.DataAnnotations;
namespace VeterinerUygulamasi.ViewModels;
public class RandevuForm { public int Id {get;set;} [Range(1,int.MaxValue)] public int EvcilHayvanId {get;set;} [Range(1,int.MaxValue)] public int VeterinerId {get;set;} [Range(1,int.MaxValue)] public int HizmetId {get;set;} [Required] public DateTime BaslangicTarihi {get;set;}=DateTime.Today.AddDays(1).AddHours(9); [StringLength(500)] public string? HayvanSahibiNotu {get;set;} }
