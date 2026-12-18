using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.ViewModels
{
    public class VeterinerMusaitlikViewModel
    {
        public int VeterinerId { get; set; }

        public string VeterinerAdi { get; set; } = string.Empty;

        public DayOfWeek Gun { get; set; }

        public TimeOnly BaslangicSaati { get; set; } = new(9, 0);

        public TimeOnly BitisSaati { get; set; } = new(17, 0);

        public List<VeterinerMusaitlik> Musaitlikler { get; set; } = new();
    }
}