using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Servisler
{
    public class VeterinerServisi
    {
        private readonly VeritabaniContext _context;

        public VeterinerServisi(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<List<Veteriner>> ListeleAsync()
        {
            return await _context.Veterinerler
                .Include(v => v.Klinik)
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();
        }

        public async Task<List<Veteriner>> AktifVeterinerleriGetirAsync()
        {
            return await _context.Veterinerler
                .Where(v => v.AktifMi)
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();
        }

        public async Task<Veteriner?> GetirAsync(int id)
        {
            return await _context.Veterinerler
                .Include(v => v.Klinik)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task EkleAsync(Veteriner veteriner)
        {
            _context.Veterinerler.Add(veteriner);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> GuncelleAsync(Veteriner veteriner)
        {
            var mevcutVeteriner = await GetirAsync(veteriner.Id);

            if (mevcutVeteriner == null)
                return false;

            mevcutVeteriner.AdSoyad = veteriner.AdSoyad;
            mevcutVeteriner.UzmanlikAlani = veteriner.UzmanlikAlani;
            mevcutVeteriner.DeneyimYili = veteriner.DeneyimYili;
            mevcutVeteriner.Hakkinda = veteriner.Hakkinda;
            mevcutVeteriner.FotografYolu = veteriner.FotografYolu;
            mevcutVeteriner.AktifMi = veteriner.AktifMi;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SilAsync(int id)
        {
            var veteriner = await GetirAsync(id);

            if (veteriner == null)
                return false;

            bool randevuVarMi = await _context.Randevular
                .AnyAsync(r => r.VeterinerId == id);

            bool asiKaydiVarMi = await _context.AsiKayitlari
                .AnyAsync(a => a.VeterinerId == id);

            if (randevuVarMi || asiKaydiVarMi || veteriner.KullaniciId != null)
                return false;

            var hizmetler = await _context.VeterinerHizmetleri
                .Where(v => v.VeterinerId == id)
                .ToListAsync();

            var musaitlikler = await _context.VeterinerMusaitlikleri
                .Where(v => v.VeterinerId == id)
                .ToListAsync();

            _context.VeterinerHizmetleri.RemoveRange(hizmetler);
            _context.VeterinerMusaitlikleri.RemoveRange(musaitlikler);
            _context.Veterinerler.Remove(veteriner);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Hizmet>> HizmetleriGetirAsync(int veterinerId)
        {
            return await _context.VeterinerHizmetleri
                .Where(v => v.VeterinerId == veterinerId)
                .Select(v => v.Hizmet)
                .ToListAsync();
        }

        public async Task<bool> HizmetleriGuncelleAsync(
            int veterinerId, List<int> hizmetIdleri)
        {
            var veteriner = await GetirAsync(veterinerId);

            if (veteriner == null)
                return false;

            var secilenIdler = hizmetIdleri.Distinct().ToList();

            var gecerliIdler = await _context.Hizmetler
                .Where(h => secilenIdler.Contains(h.Id)
                    && h.KlinikId == veteriner.KlinikId)
                .Select(h => h.Id)
                .ToListAsync();

            if (gecerliIdler.Count != secilenIdler.Count)
                return false;

            var eskiHizmetler = await _context.VeterinerHizmetleri
                .Where(v => v.VeterinerId == veterinerId)
                .ToListAsync();

            _context.VeterinerHizmetleri.RemoveRange(
                eskiHizmetler.Where(v =>
                    !secilenIdler.Contains(v.HizmetId)));

            foreach (var hizmetId in secilenIdler)
            {
                if (eskiHizmetler.Any(v => v.HizmetId == hizmetId))
                    continue;

                _context.VeterinerHizmetleri.Add(
                    new VeterinerHizmet
                    {
                        VeterinerId = veterinerId,
                        HizmetId = hizmetId
                    });
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<VeterinerMusaitlik>> MusaitlikleriGetirAsync(
            int veterinerId)
        {
            return await _context.VeterinerMusaitlikleri
                .Where(v => v.VeterinerId == veterinerId)
                .OrderBy(v => v.Gun)
                .ThenBy(v => v.BaslangicSaati)
                .ToListAsync();
        }

        public async Task<bool> MusaitlikEkleAsync(
            VeterinerMusaitlik musaitlik)
        {
            var veteriner = await GetirAsync(musaitlik.VeterinerId);

            if (veteriner == null)
                return false;

            if (musaitlik.BaslangicSaati >= musaitlik.BitisSaati)
                return false;

            if (musaitlik.BaslangicSaati < veteriner.Klinik.AcilisSaati
                || musaitlik.BitisSaati > veteriner.Klinik.KapanisSaati)
                return false;

            bool cakismaVarMi = await _context.VeterinerMusaitlikleri
                .AnyAsync(v =>
                    v.VeterinerId == musaitlik.VeterinerId &&
                    v.Gun == musaitlik.Gun &&
                    v.AktifMi &&
                    musaitlik.AktifMi &&
                    v.BaslangicSaati < musaitlik.BitisSaati &&
                    v.BitisSaati > musaitlik.BaslangicSaati);

            if (cakismaVarMi)
                return false;

            _context.VeterinerMusaitlikleri.Add(musaitlik);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MusaitlikSilAsync(int id)
        {
            var musaitlik = await _context.VeterinerMusaitlikleri
                .FindAsync(id);

            if (musaitlik == null)
                return false;

            _context.VeterinerMusaitlikleri.Remove(musaitlik);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}