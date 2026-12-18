using System.ComponentModel.DataAnnotations;

namespace VeterinerUygulamasi.Models
{
    public class Veteriner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Range(0, 60)]
        public int DeneyimYili { get; set; }

        [StringLength(1000)]
        public string? Hakkinda { get; set; }

        public string? FotografYolu { get; set; }

        public bool AktifMi { get; set; } = true;

        public int KlinikId { get; set; }

        public Klinik Klinik { get; set; } = null!;

        public string? KullaniciId { get; set; }

        public Kullanici? Kullanici { get; set; }
    }
}