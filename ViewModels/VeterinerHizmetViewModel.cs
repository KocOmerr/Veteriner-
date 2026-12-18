using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.ViewModels
{
    public class VeterinerHizmetViewModel
    {
        public int VeterinerId { get; set; }

        public string VeterinerAdi { get; set; } = string.Empty;

        public List<Hizmet> Hizmetler { get; set; } = new();

        public List<int> SecilenHizmetIdleri { get; set; } = new();
    }
}