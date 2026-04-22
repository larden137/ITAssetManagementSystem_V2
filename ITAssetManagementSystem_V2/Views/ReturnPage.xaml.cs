using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class ReturnPage : Page
    {
        public ReturnPage()
        {
            InitializeComponent();

            // povezivanje dugmadi sa metodama
            BackButton.Click += BackButton_Click;
            ReturnEquipmentButton.Click += ReturnEquipmentButton_Click;

            // odmah po otvaranju stranice ucitavam aktivna zaduzenja
            LoadActiveAssignments();
        }

        private void LoadActiveAssignments()
        {
            using var db = new AppDbContext();

            // ucitavam samo aktivna zaduzenja
            // include koristim da mogu prikazati i podatke o korisniku i opremi
            var assignments = db.Assignments
                .Include(a => a.User)
                .Include(a => a.Equipment)
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.AssignedDate)
                .ToList();

            // prikaz podataka u gridu
            ReturnsDataGrid.ItemsSource = assignments;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // vracanje na admin dashboard
            NavigationService?.Navigate(new AdminDashboardPage());
        }

        private void ReturnEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // provjera da li je odabrano zaduzenje iz tabele
            if (ReturnsDataGrid.SelectedItem is not Assignment selectedAssignment)
            {
                MessageBox.Show("Molim odaberite zaduženje koje želite razdužiti.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // trazim odabrano zaduzenje u bazi
                var assignment = db.Assignments
                    .FirstOrDefault(a => a.Id == selectedAssignment.Id);

                if (assignment == null)
                {
                    MessageBox.Show("Zaduženje nije pronađeno.");
                    return;
                }

                // trazim opremu koja pripada tom zaduzenju
                var equipment = db.Equipment
                    .FirstOrDefault(e => e.Id == assignment.EquipmentId);

                if (equipment == null)
                {
                    MessageBox.Show("Povezana oprema nije pronađena.");
                    return;
                }

                // zatvaram zaduzenje tako sto stavljam datum razduzenja
                assignment.ReturnedDate = DateTime.Now;

                // vise nije aktivno zaduzenje
                assignment.IsActive = false;

                // vracam status opreme na Available jer je sad slobodna
                equipment.Status = "Available";

                db.SaveChanges();

                MessageBox.Show("Oprema je uspješno razdužena.");

                // refresh liste nakon razduzenja
                LoadActiveAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom razduženja:\n" + ex.Message);
            }
        }
    }
}