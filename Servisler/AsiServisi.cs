using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Servisler
{
    public class AsiServisi
    {
        private readonly VeritabaniContext _context;

        public AsiServisi(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<List<AsiKaydi>> ListeleAsync()
        {
            return await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Include(a => a.Veteriner)
                .OrderByDescending(a => a.AsiTarihi)
                .ToListAsync();
        }

        public async Task<AsiKaydi?> GetirAsync(int id)
        {
            return await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Include(a => a.Veteriner)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<AsiKaydi>> HayvanAsilariniGetirAsync(
            int hayvanId, string kullaniciId)
        {
            return await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Include(a => a.Veteriner)
                .Where(a =>
                    a.EvcilHayvanId == hayvanId &&
                    a.EvcilHayvan.KullaniciId == kullaniciId)
                .OrderByDescending(a => a.AsiTarihi)
                .ToListAsync();
        }

        public async Task<List<AsiKaydi>> YaklasanAsilariGetirAsync(
            string kullaniciId)
        {
            var bugun = DateTime.Today;

            return await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Include(a => a.Veteriner)
                .Where(a =>
                    a.EvcilHayvan.KullaniciId == kullaniciId &&
                    a.SonrakiDozTarihi.HasValue &&
                    a.SonrakiDozTarihi.Value >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();
        }

        public async Task<bool> EkleAsync(AsiKaydi asiKaydi)
        {
            if (asiKaydi.SonrakiDozTarihi.HasValue &&
                asiKaydi.SonrakiDozTarihi.Value.Date
                    <= asiKaydi.AsiTarihi.Date)
                return false;

            bool hayvanVarMi = await _context.EvcilHayvanlar
                .AnyAsync(e => e.Id == asiKaydi.EvcilHayvanId);

            bool veterinerVarMi = await _context.Veterinerler
                .AnyAsync(v => v.Id == asiKaydi.VeterinerId);

            if (!hayvanVarMi || !veterinerVarMi)
                return false;

            _context.AsiKayitlari.Add(asiKaydi);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> GuncelleAsync(AsiKaydi asiKaydi)
        {
            var mevcutAsi = await GetirAsync(asiKaydi.Id);

            if (mevcutAsi == null)
                return false;

            if (asiKaydi.SonrakiDozTarihi.HasValue &&
                asiKaydi.SonrakiDozTarihi.Value.Date
                    <= asiKaydi.AsiTarihi.Date)
                return false;

            mevcutAsi.AsiAdi = asiKaydi.AsiAdi;
            mevcutAsi.AsiTarihi = asiKaydi.AsiTarihi;
            mevcutAsi.SonrakiDozTarihi = asiKaydi.SonrakiDozTarihi;
            mevcutAsi.Aciklama = asiKaydi.Aciklama;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SilAsync(int id)
        {
            var asiKaydi = await GetirAsync(id);

            if (asiKaydi == null)
                return false;

            _context.AsiKayitlari.Remove(asiKaydi);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}