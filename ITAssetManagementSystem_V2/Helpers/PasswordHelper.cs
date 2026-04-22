using System;
using System.Security.Cryptography;
using System.Text;

namespace ITAssetManagementSystem_V2.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            // pravim SHA256 objekat za hashiranje
            using var sha256 = SHA256.Create();

            // pretvaram password u niz bajtova
            byte[] bytes = Encoding.UTF8.GetBytes(password);

            // hashiram password
            byte[] hashBytes = sha256.ComputeHash(bytes);

            // vracam hash kao string da ga mogu sacuvati u bazi
            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            // hashiram password koji je korisnik unio na loginu
            string enteredHash = HashPassword(enteredPassword);

            // poredim novi hash sa hashom iz baze
            return enteredHash == storedHash;
        }
    }
}