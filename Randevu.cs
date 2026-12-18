using System.ComponentModel.DataAnnotations;

namespace VeterinerUygulamasi.Models
{
    public enum RandevuDurumu
    {
        Bekliyor,
        Onaylandi,
        Reddedildi,
        Tamamlandi,
        IptalEdildi
    }

    public class Randevu
    {
        public int Id { get; set; }

        public int EvcilHayvanId { get; set; }

        public EvcilHayvan EvcilHayvan { get; set; } = null!;

        public int VeterinerId { get; set; }

        public Veteriner Veteriner { get; set; } = null!;

        public int HizmetId { get; set; }

        public Hizmet Hizmet { get; set; } = null!;

        [Required]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        public DateTime BitisTarihi { get; set; }

        [Range(1, 480)]
        public int Sure { get; set; }

        [Range(0.01, 1000000)]
        public decimal Ucret { get; set; }

        public RandevuDurumu Durum { get; set; }
            = RandevuDurumu.Bekliyor;

        [StringLength(500)]
        public string? HayvanSahibiNotu { get; set; }

        [StringLength(2000)]
        public string? MuayeneNotu { get; set; }

        public DateTime OlusturmaTarihi { get; set; }
            = DateTime.Now;
    }
}