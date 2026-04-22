using System.Linq;
using ITAssetManagementSystem_V2.Helpers;
using ITAssetManagementSystem_V2.Models;

namespace ITAssetManagementSystem_V2.Data
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            // pravim konekciju prema bazi
            using var db = new AppDbContext();

            // ako baza ne postoji, kreiraj je
            db.Database.EnsureCreated();

            // provjera da li vec postoji admin korisnik
            if (!db.Users.Any(u => u.Username == "admin"))
            {
                // ako ne postoji, pravim default admin korisnika
                var adminUser = new User
                {
                    FullName = "System Administrator",
                    Username = "admin",

                    // password se ne cuva kao obican tekst nego kao hash
                    Password = PasswordHelper.HashPassword("admin123"),

                    Role = "Admin",
                    Department = "IT",
                    IsActive = true
                };

                // dodavanje admin korisnika u bazu
                db.Users.Add(adminUser);

                // cuvanje promjena
                db.SaveChanges();
            }
        }
    }
}