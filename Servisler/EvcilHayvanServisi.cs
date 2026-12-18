using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Servisler
{
    public class EvcilHayvanServisi
    {
        private readonly VeritabaniContext _context;

        public EvcilHayvanServisi(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<List<EvcilHayvan>> ListeleAsync()
        {
            return await _context.EvcilHayvanlar
                .Include(e => e.Kullanici)
                .OrderBy(e => e.HayvanAdi)
                .ToListAsync();
        }

        public async Task<List<EvcilHayvan>> KullaniciHayvanlariniGetirAsync(
            string kullaniciId)
        {
            return await _context.EvcilHayvanlar
                .Where(e => e.KullaniciId == kullaniciId)
                .OrderBy(e => e.HayvanAdi)
                .ToListAsync();
        }

        public async Task<EvcilHayvan?> GetirAsync(
            int id, string kullaniciId)
        {
            return await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(e =>
                    e.Id == id &&
                    e.KullaniciId == kullaniciId);
        }

        public async Task EkleAsync(
            EvcilHayvan hayvan, string kullaniciId)
        {
            hayvan.KullaniciId = kullaniciId;

            _context.EvcilHayvanlar.Add(hayvan);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> GuncelleAsync(
            EvcilHayvan hayvan, string kullaniciId)
        {
            var mevcutHayvan = await GetirAsync(
                hayvan.Id, kullaniciId);

            if (mevcutHayvan == null)
                return false;

            mevcutHayvan.HayvanAdi = hayvan.HayvanAdi;
            mevcutHayvan.Tur = hayvan.Tur;
            mevcutHayvan.Irk = hayvan.Irk;
            mevcutHayvan.DogumTarihi = hayvan.DogumTarihi;
            mevcutHayvan.Kilo = hayvan.Kilo;
            mevcutHayvan.Cinsiyet = hayvan.Cinsiyet;

            if (!string.IsNullOrWhiteSpace(hayvan.FotografYolu))
            {
                mevcutHayvan.FotografYolu = hayvan.FotografYolu;
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SilAsync(
            int id, string kullaniciId)
        {
            var hayvan = await GetirAsync(id, kullaniciId);

            if (hayvan == null)
                return false;

            bool randevuVarMi = await _context.Randevular
                .AnyAsync(r => r.EvcilHayvanId == id);

            bool asiKaydiVarMi = await _context.AsiKayitlari
                .AnyAsync(a => a.EvcilHayvanId == id);

            if (randevuVarMi || asiKaydiVarMi)
                return false;

            _context.EvcilHayvanlar.Remove(hayvan);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}