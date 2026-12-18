using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Servisler
{
    public class KlinikServisi
    {
        private readonly VeritabaniContext _context;

        public KlinikServisi(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<Klinik?> GetirAsync()
        {
            return await _context.Klinikler
                .OrderBy(k => k.Id)
                .FirstOrDefaultAsync();
        }

        public async Task KaydetAsync(Klinik klinik)
        {
            var mevcutKlinik = await GetirAsync();

            if (mevcutKlinik == null)
            {
                _context.Klinikler.Add(klinik);
            }
            else
            {
                mevcutKlinik.KlinikAdi = klinik.KlinikAdi;
                mevcutKlinik.Adres = klinik.Adres;
                mevcutKlinik.Telefon = klinik.Telefon;
                mevcutKlinik.Eposta = klinik.Eposta;
                mevcutKlinik.AcilisSaati = klinik.AcilisSaati;
                mevcutKlinik.KapanisSaati = klinik.KapanisSaati;
            }

            await _context.SaveChangesAsync();
        }
    }
}