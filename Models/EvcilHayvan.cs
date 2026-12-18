using System.ComponentModel.DataAnnotations;

namespace VeterinerUygulamasi.Models
{
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(100)]
        public string HayvanAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan türü zorunludur.")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(100)]
        public string Irk { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DogumTarihi { get; set; }

        [Range(0.001, 1000, ErrorMessage = "Geçerli bir kilo giriniz.")]
        public decimal Kilo { get; set; }

        [StringLength(20)]
        public string? Cinsiyet { get; set; }

        public string? FotografYolu { get; set; }

        [Required]
        public string KullaniciId { get; set; } = string.Empty;

        public Kullanici Kullanici { get; set; } = null!;
    }
}