using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class AssignmentHistoryPage : Page
    {
        // ovdje cuvam trenutno ucitanu historiju
        // treba mi npr. za export u csv
        private List<Assignment> _currentHistory = new();

        public AssignmentHistoryPage()
        {
            InitializeComponent();

            // povezivanje dugmadi sa metodama
            BackButton.Click += BackButton_Click;
            SearchHistoryButton.Click += SearchHistoryButton_Click;
            ClearHistoryButton.Click += ClearHistoryButton_Click;
            ExportCsvButton.Click += ExportCsvButton_Click;

            // odmah po otvaranju stranice ucitaj historiju
            LoadAssignmentHistory();
        }

        private void LoadAssignmentHistory(string searchText = "", string statusFilter = "Sve")
        {
            using var db = new AppDbContext();

            // krecem od svih assignment zapisa iz baze
            // include koristim da odmah ucitam i User i Equipment podatke
            var query = db.Assignments
                .Include(a => a.User)
                .Include(a => a.Equipment)
                .AsQueryable();

            // ako je nesto uneseno u search, filtriram rezultate
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim().ToLower();

                query = query.Where(a =>
                    a.User.FullName.ToLower().Contains(search) ||
                    a.User.Username.ToLower().Contains(search) ||
                    a.Equipment.AssetTag.ToLower().Contains(search) ||
                    a.Equipment.Name.ToLower().Contains(search) ||
                    a.Note.ToLower().Contains(search));
            }

            // dodatni filter po statusu zaduzenja
            if (statusFilter == "Aktivna")
            {
                query = query.Where(a => a.IsActive);
            }
            else if (statusFilter == "Završena")
            {
                query = query.Where(a => !a.IsActive);
            }

            // spremam rezultat u listu i sortiram od najnovijeg prema starijem
            _currentHistory = query
                .OrderByDescending(a => a.AssignedDate)
                .ToList();

            // refresh datagrida
            AssignmentHistoryDataGrid.ItemsSource = null;
            AssignmentHistoryDataGrid.ItemsSource = _currentHistory;
        }

        private void SearchHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            // uzimam trenutno odabrani status iz comboboxa
            string status = ((ComboBoxItem)FilterStatusComboBox.SelectedItem).Content.ToString() ?? "Sve";

            // ponovo ucitavam historiju sa search tekstom i status filterom
            LoadAssignmentHistory(SearchHistoryTextBox.Text, status);
        }

        private void ClearHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            // praznim search polje
            SearchHistoryTextBox.Text = string.Empty;

            // vracam combo box na pocetnu vrijednost
            FilterStatusComboBox.SelectedIndex = 0;

            // ponovo ucitavam sve podatke bez filtera
            LoadAssignmentHistory();
        }

        private void ExportCsvButton_Click(object sender, RoutedEventArgs e)
        {
            // ako nema podataka u listi, nema sta da se exportuje
            if (_currentHistory == null || _currentHistory.Count == 0)
            {
                MessageBox.Show("Nema podataka za export.");
                return;
            }

            try
            {
                // otvara prozor gdje biram gdje da sacuvam csv fajl
                var saveFileDialog = new SaveFileDialog
                {
                    Title = "Sačuvaj historiju zaduženja",
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = "assignment_history.csv"
                };

                if (saveFileDialog.ShowDialog() != true)
                {
                    return;
                }

                var sb = new StringBuilder();

                // header red za csv fajl
                sb.AppendLine("Id,FullName,Username,AssetTag,EquipmentName,AssignedDate,ReturnedDate,IsActive,Note");

                // prolazim kroz sve trenutno ucitane zapise i pravim csv redove
                foreach (var item in _currentHistory)
                {
                    string id = EscapeCsv(item.Id.ToString());
                    string fullName = EscapeCsv(item.User?.FullName ?? "");
                    string username = EscapeCsv(item.User?.Username ?? "");
                    string assetTag = EscapeCsv(item.Equipment?.AssetTag ?? "");
                    string equipmentName = EscapeCsv(item.Equipment?.Name ?? "");
                    string assignedDate = EscapeCsv(item.AssignedDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    string returnedDate = EscapeCsv(item.ReturnedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                    string isActive = EscapeCsv(item.IsActive ? "Yes" : "No");
                    string note = EscapeCsv(item.Note ?? "");

                    sb.AppendLine($"{id},{fullName},{username},{assetTag},{equipmentName},{assignedDate},{returnedDate},{isActive},{note}");
                }

                // upis gotovog teksta u csv fajl
                File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("CSV export je uspješno sačuvan.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Greška prilikom exporta:\n" + ex.Message);
            }
        }

        private static string EscapeCsv(string value)
        {
            // ako je vrijednost prazna, vrati prazno csv polje
            if (string.IsNullOrEmpty(value))
                return "\"\"";

            // ako postoje navodnici u tekstu, treba ih duplirati radi ispravnog csv formata
            value = value.Replace("\"", "\"\"");

            return $"\"{value}\"";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // vracanje na admin dashboard
            NavigationService?.Navigate(new AdminDashboardPage());
        }
    }
}