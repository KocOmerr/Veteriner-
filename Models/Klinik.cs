using System.ComponentModel.DataAnnotations;

namespace VeterinerUygulamasi.Models
{
    public class Klinik
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string KlinikAdi { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Adres { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Telefon { get; set; } = string.Empty;

        [EmailAddress]
        public string? Eposta { get; set; }

        [Required]
        public TimeOnly AcilisSaati { get; set; }

        [Required]
        public TimeOnly KapanisSaati { get; set; }
    }
}