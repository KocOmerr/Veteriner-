using Microsoft.AspNetCore.Identity;
using VeterinerUygulamasi.Models;

namespace VeterinerUygulamasi.Data
{
    public static class BaslangicVerileri
    {
        public static async Task OlusturAsync(
            IServiceProvider servisler)
        {
            var rolYoneticisi = servisler
                .GetRequiredService<RoleManager<IdentityRole>>();

            var kullaniciYoneticisi = servisler
                .GetRequiredService<UserManager<Kullanici>>();

            string[] roller = { "Admin", "Veteriner", "Uye" };

            foreach (var rol in roller)
            {
                if (!await rolYoneticisi.RoleExistsAsync(rol))
                {
                    var rolSonucu = await rolYoneticisi
                        .CreateAsync(new IdentityRole(rol));

                    if (!rolSonucu.Succeeded)
                    {
                        throw new Exception(
                            "Rol oluşturulamadı: " + rol);
                    }
                }
            }

            string adminEposta = "g201210030@sakarya.edu.tr";
            string adminSifre = "sau";

            var admin = await kullaniciYoneticisi
                .FindByEmailAsync(adminEposta);

            if (admin == null)
            {
                admin = new Kullanici
                {
                    UserName = adminEposta,
                    Email = adminEposta,
                    AdSoyad = "Sistem Yöneticisi",
                    EmailConfirmed = true,
                    KayitTarihi = DateTime.Now
                };

                var sonuc = await kullaniciYoneticisi
                    .CreateAsync(admin, adminSifre);

                if (!sonuc.Succeeded)
                {
                    throw new Exception(string.Join(", ",
                        sonuc.Errors.Select(x => x.Description)));
                }
            }

            if (!await kullaniciYoneticisi
                .IsInRoleAsync(admin, "Admin"))
            {
                var sonuc = await kullaniciYoneticisi
                    .AddToRoleAsync(admin, "Admin");

                if (!sonuc.Succeeded)
                {
                    throw new Exception(string.Join(", ",
                        sonuc.Errors.Select(x => x.Description)));
                }
            }
        }
    }
}
