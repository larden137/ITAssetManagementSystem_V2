using System.Windows;
using System.Windows.Controls;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Helpers;
using ITAssetManagementSystem_V2.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();

            
            LoginButton.Click += LoginButton_Click;
            RegistrationButton.Click += RegistrationButton_Click;
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            // Registraciju može raditi samo administrator na aplikaciji
            MessageBox.Show("Registracija će biti dodana kasnije.");
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // uzimanje vrijednosti iz polja za username i password
            string username = userNameTextBox.Text.Trim();
            string password = passwordTextBox.Password.Trim();

            // provjera da li su polja prazna
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Molim unesite username i password.");
                return;
            }

            try
            {
                // otvaranje konekcije prema bazi
                using var db = new AppDbContext();

                // trazenje korisnika po username-u
                // dodatno provjeravam da li je korisnik aktivan
                User? user = await db.Users.FirstOrDefaultAsync(u =>
                    u.Username == username &&
                    u.IsActive);

                // ako korisnik nije pronadjen, prijava ne moze proci
                if (user == null)
                {
                    MessageBox.Show("Pogrešan username ili password.");
                    return;
                }

                // provjera da li uneseni password odgovara hashovanom passwordu iz baze
                bool isPasswordValid = PasswordHelper.VerifyPassword(password, user.Password);

                // ako password nije tacan, prikazi poruku
                if (!isPasswordValid)
                {
                    MessageBox.Show("Pogrešan username ili password.");
                    return;
                }

                // ako je korisnik admin, otvori admin dashboard
                if (user.Role == "Admin")
                {
                    NavigationService?.Navigate(new AdminDashboardPage());
                }
                else
                {
                    // ako nije admin, otvori user dashboard i proslijedi korisnika
                    NavigationService?.Navigate(new UserDashboardPage(user));
                }
            }
            catch (Exception ex)
            {
                // hvatanje greske ako nesto pukne tokom prijave
                MessageBox.Show("Greška prilikom prijave:\n" + ex.Message);
            }
        }
    }
}