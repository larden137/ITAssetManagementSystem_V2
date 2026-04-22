using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ClosedXML.Excel;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Models;
using Microsoft.Win32;
using ITAssetManagementSystem_V2.Helpers;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class UsersPage : Page
    {
        // ovdje cuvam id od trenutno odabranog korisnika iz tabele
        private int? _selectedUserId = null;

        // ovdje cuvam trenutno ucitanu listu korisnika
        // ovo mi treba npr. za export u csv
        private List<User> _currentUsers = new();

        public UsersPage()
        {
            InitializeComponent();

            // povezivanje dugmadi i dogadjaja sa metodama
            BackButton.Click += BackButton_Click;
            SaveUserButton.Click += SaveUserButton_Click;
            UpdateUserButton.Click += UpdateUserButton_Click;
            DeactivateUserButton.Click += DeactivateUserButton_Click;
            ImportUsersButton.Click += ImportUsersButton_Click;
            ExportUsersCsvButton.Click += ExportUsersCsvButton_Click;
            UsersDataGrid.SelectionChanged += UsersDataGrid_SelectionChanged;

            SearchUsersButton.Click += SearchUsersButton_Click;
            ClearSearchUsersButton.Click += ClearSearchUsersButton_Click;

            // cim se stranica otvori, ucitaj korisnike iz baze
            LoadUsers();
        }

        private void LoadUsers(string searchText = "")
        {
            using var db = new AppDbContext();

            // pocinjem od svih korisnika iz baze
            var query = db.Users.AsQueryable();

            // ako je nesto uneseno u search, filtriram listu
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim().ToLower();

                query = query.Where(u =>
                    u.FullName.ToLower().Contains(search) ||
                    u.Username.ToLower().Contains(search) ||
                    u.Department.ToLower().Contains(search));
            }

            // spremam rezultat u listu i sortiram po Id
            _currentUsers = query
                .OrderBy(u => u.Id)
                .ToList();

            // refresh tabele
            UsersDataGrid.ItemsSource = null;
            UsersDataGrid.ItemsSource = _currentUsers;
        }

        private void SearchUsersButton_Click(object sender, RoutedEventArgs e)
        {
            // pretraga korisnika po tekstu iz search polja
            LoadUsers(SearchUsersTextBox.Text);
        }

        private void ClearSearchUsersButton_Click(object sender, RoutedEventArgs e)
        {
            // praznim search polje i vracam punu listu
            SearchUsersTextBox.Text = string.Empty;
            LoadUsers();
        }

        private void ExportUsersCsvButton_Click(object sender, RoutedEventArgs e)
        {
            // ako nema korisnika u listi, nema sta da se exportuje
            if (_currentUsers == null || _currentUsers.Count == 0)
            {
                MessageBox.Show("Nema korisnika za export.");
                return;
            }

            try
            {
                // otvara prozor gdje biram gdje da sacuvam csv fajl
                var saveFileDialog = new SaveFileDialog
                {
                    Title = "Sačuvaj korisnike",
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = "users_export.csv"
                };

                if (saveFileDialog.ShowDialog() != true)
                {
                    return;
                }

                var sb = new StringBuilder();

                // header kolone u csv fajlu
                sb.AppendLine("Id,FullName,Username,Password,Role,Department,IsActive");

                // prolazim kroz sve trenutno ucitane korisnike i zapisujem ih u csv
                foreach (var user in _currentUsers)
                {
                    string id = EscapeCsv(user.Id.ToString());
                    string fullName = EscapeCsv(user.FullName);
                    string username = EscapeCsv(user.Username);
                    string password = EscapeCsv(user.Password);
                    string role = EscapeCsv(user.Role);
                    string department = EscapeCsv(user.Department);
                    string isActive = EscapeCsv(user.IsActive ? "true" : "false");

                    sb.AppendLine($"{id},{fullName},{username},{password},{role},{department},{isActive}");
                }

                // upis gotovog csv teksta u fajl
                File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("CSV export korisnika je uspješno sačuvan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom exporta korisnika:\n" + ex.Message);
            }
        }

        private void UsersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // ako nije odabran nijedan korisnik, nista ne radi
            if (UsersDataGrid.SelectedItem is not User selectedUser)
            {
                return;
            }

            // pamtim id odabranog korisnika radi update-a
            _selectedUserId = selectedUser.Id;

            // popunjavam formu desno podacima iz odabranog reda
            FullNameTextBox.Text = selectedUser.FullName;
            UsernameTextBox.Text = selectedUser.Username;

            // password ne prikazujem iz baze jer je hashovan
            PasswordTextBox.Text = string.Empty;

            DepartmentTextBox.Text = selectedUser.Department;
            IsActiveCheckBox.IsChecked = selectedUser.IsActive;

            // postavljanje role u combobox
            if (selectedUser.Role == "Admin")
            {
                RoleComboBox.SelectedIndex = 1;
            }
            else
            {
                RoleComboBox.SelectedIndex = 0;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // vracanje na admin dashboard
            NavigationService?.Navigate(new AdminDashboardPage());
        }

        private void SaveUserButton_Click(object sender, RoutedEventArgs e)
        {
            // uzimam podatke iz forme
            string fullName = FullNameTextBox.Text.Trim();
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();
            string department = DepartmentTextBox.Text.Trim();
            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString() ?? "User";
            bool isActive = IsActiveCheckBox.IsChecked ?? true;

            // osnovna validacija
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Full Name, Username i Password su obavezni.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // provjera da li vec postoji isti username
                bool usernameExists = db.Users.Any(u => u.Username == username);
                if (usernameExists)
                {
                    MessageBox.Show("Korisnik sa tim username već postoji.");
                    return;
                }

                // pravljenje novog korisnika
                var user = new User
                {
                    FullName = fullName,
                    Username = username,

                    // password se ne cuva kao obican tekst nego kao hash
                    Password = PasswordHelper.HashPassword(password),

                    Department = department,
                    Role = role,
                    IsActive = isActive
                };

                // dodavanje korisnika u bazu
                db.Users.Add(user);
                db.SaveChanges();

                MessageBox.Show("Korisnik je uspješno dodan.");

                // ciscenje forme i refresh liste
                ClearForm();
                LoadUsers(SearchUsersTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom spašavanja korisnika:\n" + ex.Message);
            }
        }

        private void UpdateUserButton_Click(object sender, RoutedEventArgs e)
        {
            // prvo mora biti odabran korisnik iz tabele
            if (_selectedUserId == null)
            {
                MessageBox.Show("Molim prvo odaberite korisnika iz tabele.");
                return;
            }

            // uzimam trenutne vrijednosti iz forme
            string fullName = FullNameTextBox.Text.Trim();
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();
            string department = DepartmentTextBox.Text.Trim();
            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString() ?? "User";
            bool isActive = IsActiveCheckBox.IsChecked ?? true;

            // kod update-a full name i username moraju biti uneseni
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Full Name i Username su obavezni.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // provjera da li neki drugi korisnik vec koristi isti username
                bool usernameExists = db.Users.Any(u =>
                    u.Username == username && u.Id != _selectedUserId.Value);

                if (usernameExists)
                {
                    MessageBox.Show("Drugi korisnik već koristi taj username.");
                    return;
                }

                // trazim korisnika kojeg mijenjam
                var user = db.Users.FirstOrDefault(u => u.Id == _selectedUserId.Value);
                if (user == null)
                {
                    MessageBox.Show("Korisnik nije pronađen.");
                    return;
                }

                // ne dozvoljavam da admin vise ne bude admin
                if (user.Username == "admin" && role != "Admin")
                {
                    MessageBox.Show("Admin korisnik mora ostati Admin.");
                    return;
                }

                // update osnovnih podataka
                user.FullName = fullName;
                user.Username = username;

                // password mijenjam samo ako je unesen novi
                // ako je polje prazno, ostaje stari password
                if (!string.IsNullOrWhiteSpace(password))
                {
                    user.Password = PasswordHelper.HashPassword(password);
                }

                user.Department = department;
                user.Role = role;
                user.IsActive = isActive;

                db.SaveChanges();

                MessageBox.Show("Korisnik je uspješno ažuriran.");

                // ciscenje forme i refresh liste
                ClearForm();
                LoadUsers(SearchUsersTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom ažuriranja korisnika:\n" + ex.Message);
            }
        }

        private void DeactivateUserButton_Click(object sender, RoutedEventArgs e)
        {
            // prvo mora biti odabran korisnik iz tabele
            if (UsersDataGrid.SelectedItem is not User selectedUser)
            {
                MessageBox.Show("Molim odaberite korisnika iz tabele.");
                return;
            }

            // admin korisnika ne dozvoljavam deaktivirati
            if (selectedUser.Username == "admin")
            {
                MessageBox.Show("Admin korisnik se ne može deaktivirati.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // trazim korisnika u bazi
                var user = db.Users.FirstOrDefault(u => u.Id == selectedUser.Id);
                if (user == null)
                {
                    MessageBox.Show("Korisnik nije pronađen.");
                    return;
                }

                // samo gasim korisnika, ne brisem ga iz baze
                user.IsActive = false;
                db.SaveChanges();

                MessageBox.Show("Korisnik je deaktiviran.");

                // refresh forme i tabele
                ClearForm();
                LoadUsers(SearchUsersTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom deaktivacije korisnika:\n" + ex.Message);
            }
        }

        private void ImportUsersButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // biranje excel fajla za import
                var openFileDialog = new OpenFileDialog
                {
                    Title = "Odaberite Excel fajl za import korisnika",
                    Filter = "Excel Files (*.xlsx)|*.xlsx"
                };

                if (openFileDialog.ShowDialog() != true)
                {
                    return;
                }

                int importedCount = 0;
                int skippedCount = 0;

                // otvaranje excel fajla
                using var workbook = new XLWorkbook(openFileDialog.FileName);
                var worksheet = workbook.Worksheet(1);

                // preskacem prvi red jer je to header
                var rows = worksheet.RowsUsed().Skip(1);

                using var db = new AppDbContext();

                foreach (var row in rows)
                {
                    // citanje podataka iz excel reda
                    string fullName = row.Cell(1).GetValue<string>().Trim();
                    string username = row.Cell(2).GetValue<string>().Trim();
                    string password = row.Cell(3).GetValue<string>().Trim();
                    string role = row.Cell(4).GetValue<string>().Trim();
                    string department = row.Cell(5).GetValue<string>().Trim();
                    string isActiveText = row.Cell(6).GetValue<string>().Trim();

                    // ako fale obavezna polja, preskacem red
                    if (string.IsNullOrWhiteSpace(fullName) ||
                        string.IsNullOrWhiteSpace(username) ||
                        string.IsNullOrWhiteSpace(password))
                    {
                        skippedCount++;
                        continue;
                    }

                    // ako vec postoji isti username, preskacem red
                    bool usernameExists = db.Users.Any(u => u.Username == username);
                    if (usernameExists)
                    {
                        skippedCount++;
                        continue;
                    }

                    // ako role nije unesena, stavljam User
                    if (string.IsNullOrWhiteSpace(role))
                    {
                        role = "User";
                    }

                    // podrazumijevano je korisnik aktivan
                    bool isActive = true;
                    if (!string.IsNullOrWhiteSpace(isActiveText))
                    {
                        bool.TryParse(isActiveText, out isActive);
                    }

                    // pravljenje korisnika iz excel reda
                    var user = new User
                    {
                        FullName = fullName,
                        Username = username,

                        // i kod importa password ide kao hash
                        Password = PasswordHelper.HashPassword(password),

                        Role = role,
                        Department = department,
                        IsActive = isActive
                    };

                    db.Users.Add(user);
                    importedCount++;
                }

                db.SaveChanges();

                MessageBox.Show(
                    $"Import završen.\n\nUvezeno: {importedCount}\nPreskočeno: {skippedCount}",
                    "Import korisnika");

                // refresh liste nakon importa
                LoadUsers(SearchUsersTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom importa korisnika:\n" + ex.Message);
            }
        }

        private static string EscapeCsv(string value)
        {
            // ako je vrijednost prazna, vrati prazno polje u csv formatu
            if (string.IsNullOrEmpty(value))
                return "\"\"";

            // dupli navodnici se moraju escape-ovati za csv
            value = value.Replace("\"", "\"\"");

            return $"\"{value}\"";
        }

        private void ClearForm()
        {
            // reset odabranog korisnika
            _selectedUserId = null;

            // praznjenje input polja
            FullNameTextBox.Text = string.Empty;
            UsernameTextBox.Text = string.Empty;
            PasswordTextBox.Text = string.Empty;
            DepartmentTextBox.Text = string.Empty;

            // vracanje default vrijednosti
            RoleComboBox.SelectedIndex = 0;
            IsActiveCheckBox.IsChecked = true;

            // sklanjanje selekcije iz tabele
            UsersDataGrid.SelectedItem = null;
        }
    }
}