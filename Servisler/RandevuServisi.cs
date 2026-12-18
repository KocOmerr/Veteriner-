using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Servisler
{
    public class RandevuServisi
    {
        private readonly VeritabaniContext _context;

        public RandevuServisi(VeritabaniContext context)
        {
            _context = context;
        }

        private IQueryable<Randevu> RandevuSorgusu()
        {
            return _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet);
        }

        public async Task<List<Randevu>> ListeleAsync()
        {
            return await RandevuSorgusu()
                .OrderByDescending(r => r.BaslangicTarihi)
                .ToListAsync();
        }

        public async Task<List<Randevu>> KullaniciRandevulariAsync(
            string kullaniciId)
        {
            return await RandevuSorgusu()
                .Where(r => r.EvcilHayvan.KullaniciId == kullaniciId)
                .OrderByDescending(r => r.BaslangicTarihi)
                .ToListAsync();
        }

        public async Task<List<Randevu>> VeterinerRandevulariAsync(
            string kullaniciId)
        {
            return await RandevuSorgusu()
                .Where(r => r.Veteriner.KullaniciId == kullaniciId)
                .OrderByDescending(r => r.BaslangicTarihi)
                .ToListAsync();
        }

        public async Task<Randevu?> GetirAsync(int id)
        {
            return await RandevuSorgusu()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<string?> UygunlukKontrolAsync(
            int veterinerId,
            int hizmetId,
            DateTime baslangic,
            int? haricRandevuId = null)
        {
            if (baslangic <= DateTime.Now)
                return "Geçmiş tarihe randevu alınamaz.";

            var hizmet = await _context.Hizmetler
                .FirstOrDefaultAsync(h =>
                    h.Id == hizmetId && h.AktifMi);

            if (hizmet == null)
                return "Hizmet bulunamadı.";

            var veteriner = await _context.Veterinerler
                .Include(v => v.Klinik)
                .FirstOrDefaultAsync(v =>
                    v.Id == veterinerId && v.AktifMi);

            if (veteriner == null)
                return "Veteriner bulunamadı.";

            if (veteriner.KlinikId != hizmet.KlinikId)
                return "Veteriner ve hizmet aynı klinikte değil.";

            bool hizmetVarMi = await _context.VeterinerHizmetleri
                .AnyAsync(v =>
                    v.VeterinerId == veterinerId &&
                    v.HizmetId == hizmetId);

            if (!hizmetVarMi)
                return "Veteriner bu hizmeti vermiyor.";

            var bitis = baslangic.AddMinutes(hizmet.Sure);

            var baslangicSaati = TimeOnly.FromDateTime(baslangic);
            var bitisSaati = TimeOnly.FromDateTime(bitis);

            if (baslangic.Date != bitis.Date)
                return "Randevu aynı gün içerisinde bitmelidir.";

            if (baslangicSaati < veteriner.Klinik.AcilisSaati ||
                bitisSaati > veteriner.Klinik.KapanisSaati)
                return "Klinik çalışma saatleri dışında.";

            bool musaitMi = await _context.VeterinerMusaitlikleri
                .AnyAsync(v =>
                    v.VeterinerId == veterinerId &&
                    v.Gun == baslangic.DayOfWeek &&
                    v.AktifMi &&
                    v.BaslangicSaati <= baslangicSaati &&
                    v.BitisSaati >= bitisSaati);

            if (!musaitMi)
                return "Veteriner seçilen saatlerde müsait değil.";

            bool cakismaVarMi = await _context.Randevular
                .AnyAsync(r =>
                    r.VeterinerId == veterinerId &&
                    (!haricRandevuId.HasValue ||
                        r.Id != haricRandevuId.Value) &&
                    r.Durum != RandevuDurumu.Reddedildi &&
                    r.Durum != RandevuDurumu.IptalEdildi &&
                    r.BaslangicTarihi < bitis &&
                    r.BitisTarihi > baslangic);

            if (cakismaVarMi)
                return "Seçilen saat başka bir randevuyla çakışıyor.";

            return null;
        }

        public async Task<List<DateTime>> UygunSaatleriGetirAsync(
            int veterinerId,
            int hizmetId,
            DateTime tarih)
        {
            var uygunSaatler = new List<DateTime>();

            var hizmet = await _context.Hizmetler
                .FirstOrDefaultAsync(h =>
                    h.Id == hizmetId && h.AktifMi);

            if (hizmet == null)
                return uygunSaatler;

            var musaitlikler = await _context.VeterinerMusaitlikleri
                .Where(v =>
                    v.VeterinerId == veterinerId &&
                    v.Gun == tarih.DayOfWeek &&
                    v.AktifMi)
                .ToListAsync();

            foreach (var musaitlik in musaitlikler)
            {
                var saat = tarih.Date.Add(
                    musaitlik.BaslangicSaati.ToTimeSpan());

                var bitis = tarih.Date.Add(
                    musaitlik.BitisSaati.ToTimeSpan());

                while (saat.AddMinutes(hizmet.Sure) <= bitis)
                {
                    var hata = await UygunlukKontrolAsync(
                        veterinerId, hizmetId, saat);

                    if (hata == null)
                        uygunSaatler.Add(saat);

                    saat = saat.AddMinutes(15);
                }
            }

            return uygunSaatler
                .Distinct()
                .OrderBy(s => s)
                .ToList();
        }

        public async Task<string?> EkleAsync(
            Randevu randevu, string kullaniciId)
        {
            await using var islem =
                await _context.Database.BeginTransactionAsync();

            bool hayvanVarMi = await _context.EvcilHayvanlar
                .AnyAsync(e =>
                    e.Id == randevu.EvcilHayvanId &&
                    e.KullaniciId == kullaniciId);

            if (!hayvanVarMi)
                return "Evcil hayvan bulunamadı veya size ait değil.";

            var hata = await UygunlukKontrolAsync(
                randevu.VeterinerId,
                randevu.HizmetId,
                randevu.BaslangicTarihi);

            if (hata != null)
                return hata;

            var hizmet = await _context.Hizmetler
                .FindAsync(randevu.HizmetId);

            if (hizmet == null)
                return "Hizmet bulunamadı.";

            randevu.Sure = hizmet.Sure;
            randevu.Ucret = hizmet.Ucret;

            randevu.BitisTarihi = randevu.BaslangicTarihi
                .AddMinutes(hizmet.Sure);

            randevu.Durum = RandevuDurumu.Bekliyor;
            randevu.MuayeneNotu = null;
            randevu.OlusturmaTarihi = DateTime.Now;

            _context.Randevular.Add(randevu);

            await _context.SaveChangesAsync();
            await islem.CommitAsync();

            return null;
        }

        public async Task<string?> GuncelleAsync(
            Randevu randevu, string kullaniciId)
        {
            await using var islem =
                await _context.Database.BeginTransactionAsync();

            var mevcutRandevu = await GetirAsync(randevu.Id);

            if (mevcutRandevu == null ||
                mevcutRandevu.EvcilHayvan.KullaniciId != kullaniciId)
                return "Randevu bulunamadı.";

            if (mevcutRandevu.Durum != RandevuDurumu.Bekliyor)
                return "Sadece bekleyen randevular düzenlenebilir.";

            var hata = await UygunlukKontrolAsync(
                randevu.VeterinerId,
                randevu.HizmetId,
                randevu.BaslangicTarihi,
                randevu.Id);

            if (hata != null)
                return hata;

            var hizmet = await _context.Hizmetler
                .FindAsync(randevu.HizmetId);

            if (hizmet == null)
                return "Hizmet bulunamadı.";

            mevcutRandevu.VeterinerId = randevu.VeterinerId;
            mevcutRandevu.HizmetId = randevu.HizmetId;
            mevcutRandevu.BaslangicTarihi = randevu.BaslangicTarihi;
            mevcutRandevu.Sure = hizmet.Sure;
            mevcutRandevu.Ucret = hizmet.Ucret;

            mevcutRandevu.BitisTarihi = randevu.BaslangicTarihi
                .AddMinutes(hizmet.Sure);

            mevcutRandevu.HayvanSahibiNotu =
                randevu.HayvanSahibiNotu;

            await _context.SaveChangesAsync();
            await islem.CommitAsync();

            return null;
        }

        public async Task<bool> DurumGuncelleAsync(
            int id,
            RandevuDurumu durum,
            string kullaniciId,
            bool adminMi)
        {
            var randevu = await GetirAsync(id);

            if (randevu == null)
                return false;

            if (!adminMi &&
                randevu.Veteriner.KullaniciId != kullaniciId)
                return false;

            if (randevu.Durum != RandevuDurumu.Bekliyor)
                return false;

            if (durum != RandevuDurumu.Onaylandi &&
                durum != RandevuDurumu.Reddedildi)
                return false;

            if (durum == RandevuDurumu.Onaylandi &&
                randevu.BaslangicTarihi <= DateTime.Now)
                return false;

            randevu.Durum = durum;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MuayeneTamamlaAsync(
            int id,
            string muayeneNotu,
            string kullaniciId)
        {
            var randevu = await GetirAsync(id);

            if (randevu == null)
                return false;

            if (randevu.Veteriner.KullaniciId != kullaniciId)
                return false;

            if (randevu.Durum != RandevuDurumu.Onaylandi)
                return false;

            if (randevu.BaslangicTarihi > DateTime.Now)
                return false;

            if (string.IsNullOrWhiteSpace(muayeneNotu) ||
                muayeneNotu.Length > 2000)
                return false;

            randevu.MuayeneNotu = muayeneNotu;
            randevu.Durum = RandevuDurumu.Tamamlandi;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IptalEtAsync(
            int id, string kullaniciId)
        {
            var randevu = await GetirAsync(id);

            if (randevu == null ||
                randevu.EvcilHayvan.KullaniciId != kullaniciId)
                return false;

            if (randevu.Durum != RandevuDurumu.Bekliyor &&
                randevu.Durum != RandevuDurumu.Onaylandi)
                return false;

            if (randevu.BaslangicTarihi <= DateTime.Now)
                return false;

            randevu.Durum = RandevuDurumu.IptalEdildi;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SilAsync(int id)
        {
            var randevu = await GetirAsync(id);

            if (randevu == null)
                return false;

            if (randevu.Durum != RandevuDurumu.IptalEdildi &&
                randevu.Durum != RandevuDurumu.Reddedildi)
                return false;

            _context.Randevular.Remove(randevu);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}