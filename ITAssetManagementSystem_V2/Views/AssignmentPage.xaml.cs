using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class AssignmentPage : Page
    {
        public AssignmentPage()
        {
            InitializeComponent();

            // povezivanje dugmadi sa metodama
            BackButton.Click += BackButton_Click;
            SaveAssignmentButton.Click += SaveAssignmentButton_Click;

            // odmah po otvaranju stranice ucitavam podatke
            LoadUsers();
            LoadAvailableEquipment();
            LoadAssignments();
        }

        private void LoadUsers()
        {
            using var db = new AppDbContext();

            // ucitavam samo aktivne korisnike
            var users = db.Users
                .Where(u => u.IsActive)
                .OrderBy(u => u.FullName)
                .ToList();

            // punim combo box korisnicima
            UserComboBox.ItemsSource = users;
        }

        private void LoadAvailableEquipment()
        {
            using var db = new AppDbContext();

            // ucitavam samo opremu koja je trenutno dostupna za zaduzenje
            var equipment = db.Equipment
                .Where(e => e.Status == "Available")
                .OrderBy(e => e.AssetTag)
                .ToList();

            // punim combo box opremom
            EquipmentComboBox.ItemsSource = equipment;
        }

        private void LoadAssignments()
        {
            using var db = new AppDbContext();

            // ucitavam samo aktivna zaduzenja
            // include koristim da mogu prikazati i korisnika i opremu u tabeli
            var assignments = db.Assignments
                .Include(a => a.User)
                .Include(a => a.Equipment)
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.AssignedDate)
                .ToList();

            // prikaz podataka u gridu
            AssignmentsDataGrid.ItemsSource = assignments;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // vracanje na admin dashboard
            NavigationService?.Navigate(new AdminDashboardPage());
        }

        private void SaveAssignmentButton_Click(object sender, RoutedEventArgs e)
        {
            // provjera da li je odabran korisnik
            if (UserComboBox.SelectedItem is not User selectedUser)
            {
                MessageBox.Show("Molim odaberite korisnika.");
                return;
            }

            // provjera da li je odabrana oprema
            if (EquipmentComboBox.SelectedItem is not Equipment selectedEquipment)
            {
                MessageBox.Show("Molim odaberite opremu.");
                return;
            }

            // uzimam napomenu iz textboxa
            string note = NoteTextBox.Text.Trim();

            try
            {
                using var db = new AppDbContext();

                // opet trazim opremu iz baze po Id
                // ovo radim da budem siguran da radim sa svjezim podacima iz baze
                var equipment = db.Equipment.FirstOrDefault(e => e.Id == selectedEquipment.Id);
                if (equipment == null)
                {
                    MessageBox.Show("Odabrana oprema nije pronađena.");
                    return;
                }

                // dodatna provjera da je oprema stvarno dostupna
                if (equipment.Status != "Available")
                {
                    MessageBox.Show("Oprema nije dostupna za zaduženje.");
                    return;
                }

                // pravim novi zapis o zaduzenju
                var assignment = new Assignment
                {
                    UserId = selectedUser.Id,
                    EquipmentId = equipment.Id,
                    AssignedDate = DateTime.Now,
                    ReturnedDate = null,
                    IsActive = true,
                    Note = note
                };

                // dodajem novo zaduzenje u bazu
                db.Assignments.Add(assignment);

                // mijenjam status opreme jer vise nije slobodna
                equipment.Status = "Assigned";

                db.SaveChanges();

                MessageBox.Show("Oprema je uspješno zadužena.");

                // nakon uspjesnog unosa cistim formu i refresham podatke
                ClearForm();
                LoadAvailableEquipment();
                LoadAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom zaduženja:\n" + ex.Message);
            }
        }

        private void ClearForm()
        {
            // reset izbora u combo boxovima
            UserComboBox.SelectedIndex = -1;
            EquipmentComboBox.SelectedIndex = -1;

            // praznim napomenu
            NoteTextBox.Text = string.Empty;
        }
    }
}