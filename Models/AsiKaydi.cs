using System.ComponentModel.DataAnnotations;

namespace VeterinerUygulamasi.Models
{
    public class AsiKaydi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        public string AsiAdi { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime AsiTarihi { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SonrakiDozTarihi { get; set; }

        [StringLength(500)]
        public string? Aciklama { get; set; }

        public int EvcilHayvanId { get; set; }

        public EvcilHayvan EvcilHayvan { get; set; } = null!;

        public int VeterinerId { get; set; }

        public Veteriner Veteriner { get; set; } = null!;
    }
}