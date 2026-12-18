using System.ComponentModel.DataAnnotations;

namespace VeterinerUygulamasi.Models
{
    public class Hizmet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        public string HizmetAdi { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Range(1, 480, ErrorMessage = "Süre 1-480 dakika arasında olmalıdır.")]
        public int Sure { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        public decimal Ucret { get; set; }

        public bool AktifMi { get; set; } = true;

        public int KlinikId { get; set; }

        public Klinik Klinik { get; set; } = null!;
    }
}