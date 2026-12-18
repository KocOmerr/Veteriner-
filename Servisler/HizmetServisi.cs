using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Servisler
{
    public class HizmetServisi
    {
        private readonly VeritabaniContext _context;

        public HizmetServisi(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<List<Hizmet>> ListeleAsync()
        {
            return await _context.Hizmetler
                .Include(h => h.Klinik)
                .OrderBy(h => h.HizmetAdi)
                .ToListAsync();
        }

        public async Task<List<Hizmet>> AktifHizmetleriGetirAsync()
        {
            return await _context.Hizmetler
                .Where(h => h.AktifMi)
                .OrderBy(h => h.HizmetAdi)
                .ToListAsync();
        }

        public async Task<Hizmet?> GetirAsync(int id)
        {
            return await _context.Hizmetler
                .Include(h => h.Klinik)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task EkleAsync(Hizmet hizmet)
        {
            _context.Hizmetler.Add(hizmet);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> GuncelleAsync(Hizmet hizmet)
        {
            var mevcutHizmet = await GetirAsync(hizmet.Id);

            if (mevcutHizmet == null)
                return false;

            mevcutHizmet.HizmetAdi = hizmet.HizmetAdi;
            mevcutHizmet.Aciklama = hizmet.Aciklama;
            mevcutHizmet.Sure = hizmet.Sure;
            mevcutHizmet.Ucret = hizmet.Ucret;
            mevcutHizmet.AktifMi = hizmet.AktifMi;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SilAsync(int id)
        {
            var hizmet = await GetirAsync(id);

            if (hizmet == null)
                return false;

            bool randevuVarMi = await _context.Randevular
                .AnyAsync(r => r.HizmetId == id);

            if (randevuVarMi)
                return false;

            var baglantilar = await _context.VeterinerHizmetleri
                .Where(v => v.HizmetId == id)
                .ToListAsync();

            _context.VeterinerHizmetleri.RemoveRange(baglantilar);
            _context.Hizmetler.Remove(hizmet);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}