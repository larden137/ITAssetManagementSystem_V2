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

namespace ITAssetManagementSystem_V2.Views
{
    public partial class EquipmentPage : Page
    {
        // ovdje cuvam id od trenutno odabrane opreme
        private int? _selectedEquipmentId = null;

        // lista trenutno ucitane opreme
        // ovo koristim npr. za export u csv
        private List<Equipment> _currentEquipment = new();

        public EquipmentPage()
        {
            InitializeComponent();

            // povezivanje dugmadi i dogadjaja sa metodama
            BackButton.Click += BackButton_Click;
            SaveEquipmentButton.Click += SaveEquipmentButton_Click;
            UpdateEquipmentButton.Click += UpdateEquipmentButton_Click;
            DeleteEquipmentButton.Click += DeleteEquipmentButton_Click;
            ReactivateEquipmentButton.Click += ReactivateEquipmentButton_Click;
            ImportEquipmentButton.Click += ImportEquipmentButton_Click;
            ExportEquipmentCsvButton.Click += ExportEquipmentCsvButton_Click;
            EquipmentDataGrid.SelectionChanged += EquipmentDataGrid_SelectionChanged;

            SearchEquipmentButton.Click += SearchEquipmentButton_Click;
            ClearSearchEquipmentButton.Click += ClearSearchEquipmentButton_Click;

            // odmah po otvaranju stranice ucitavam opremu
            LoadEquipment();
        }

        private void LoadEquipment(string searchText = "", string stateFilter = "Aktivna")
        {
            using var db = new AppDbContext();

            // krecem od sve opreme iz baze
            var query = db.Equipment.AsQueryable();

            // filter po statusu aktivna / deaktivirana / sve
            if (stateFilter == "Aktivna")
            {
                query = query.Where(e => e.IsActive);
            }
            else if (stateFilter == "Deaktivirana")
            {
                query = query.Where(e => !e.IsActive);
            }

            // dodatni search po tekstu ako je nesto uneseno
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim().ToLower();

                query = query.Where(e =>
                    e.AssetTag.ToLower().Contains(search) ||
                    e.Name.ToLower().Contains(search) ||
                    e.Brand.ToLower().Contains(search) ||
                    e.Category.ToLower().Contains(search));
            }

            // spremam rezultat u listu i sortiram po id
            _currentEquipment = query
                .OrderBy(e => e.Id)
                .ToList();

            // refresh tabele
            EquipmentDataGrid.ItemsSource = null;
            EquipmentDataGrid.ItemsSource = _currentEquipment;
        }

        private string GetSelectedStateFilter()
        {
            // uzimam trenutno odabrani filter iz comboboxa
            return ((ComboBoxItem)FilterEquipmentStateComboBox.SelectedItem).Content.ToString() ?? "Aktivna";
        }

        private void SearchEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // ucitavanje opreme sa search tekstom i odabranim filterom
            LoadEquipment(SearchEquipmentTextBox.Text, GetSelectedStateFilter());
        }

        private void ClearSearchEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // ciscenje search polja i vracanje filtera na pocetnu vrijednost
            SearchEquipmentTextBox.Text = string.Empty;
            FilterEquipmentStateComboBox.SelectedIndex = 0;
            LoadEquipment();
        }

        private void ExportEquipmentCsvButton_Click(object sender, RoutedEventArgs e)
        {
            // ako nema opreme u listi, nema sta da se exportuje
            if (_currentEquipment == null || _currentEquipment.Count == 0)
            {
                MessageBox.Show("Nema opreme za export.");
                return;
            }

            try
            {
                // otvara prozor gdje biram gdje da sacuvam csv fajl
                var saveFileDialog = new SaveFileDialog
                {
                    Title = "Sačuvaj opremu",
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = "equipment_export.csv"
                };

                if (saveFileDialog.ShowDialog() != true)
                {
                    return;
                }

                var sb = new StringBuilder();

                // header kolone za csv fajl
                sb.AppendLine("Id,AssetTag,Name,Category,Brand,Model,SerialNumber,QRCode,Status,IsActive");

                // prolazim kroz trenutno ucitanu opremu i upisujem redove
                foreach (var item in _currentEquipment)
                {
                    string id = EscapeCsv(item.Id.ToString());
                    string assetTag = EscapeCsv(item.AssetTag);
                    string name = EscapeCsv(item.Name);
                    string category = EscapeCsv(item.Category);
                    string brand = EscapeCsv(item.Brand);
                    string model = EscapeCsv(item.Model);
                    string serialNumber = EscapeCsv(item.SerialNumber);
                    string qrCode = EscapeCsv(item.QRCode);
                    string status = EscapeCsv(item.Status);
                    string isActive = EscapeCsv(item.IsActive ? "true" : "false");

                    sb.AppendLine($"{id},{assetTag},{name},{category},{brand},{model},{serialNumber},{qrCode},{status},{isActive}");
                }

                // cuvanje gotovog csv sadrzaja u fajl
                File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("CSV export opreme je uspješno sačuvan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom exporta opreme:\n" + ex.Message);
            }
        }

        private void EquipmentDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // ako nije odabran nijedan red, nista ne radi
            if (EquipmentDataGrid.SelectedItem is not Equipment selectedEquipment)
            {
                return;
            }

            // pamtim id odabrane opreme radi update/deactivate/reactivate akcija
            _selectedEquipmentId = selectedEquipment.Id;

            // popunjavam formu desno podacima iz odabranog reda
            AssetTagTextBox.Text = selectedEquipment.AssetTag;
            NameTextBox.Text = selectedEquipment.Name;
            CategoryTextBox.Text = selectedEquipment.Category;
            BrandTextBox.Text = selectedEquipment.Brand;
            ModelTextBox.Text = selectedEquipment.Model;
            SerialNumberTextBox.Text = selectedEquipment.SerialNumber;
            QRCodeTextBox.Text = selectedEquipment.QRCode;

            // postavljanje statusa u combobox
            switch (selectedEquipment.Status)
            {
                case "Available":
                    StatusComboBox.SelectedIndex = 0;
                    break;
                case "Assigned":
                    StatusComboBox.SelectedIndex = 1;
                    break;
                case "Broken":
                    StatusComboBox.SelectedIndex = 2;
                    break;
                case "In Service":
                    StatusComboBox.SelectedIndex = 3;
                    break;
                default:
                    StatusComboBox.SelectedIndex = 0;
                    break;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // vracanje na admin dashboard
            NavigationService?.Navigate(new AdminDashboardPage());
        }

        private void SaveEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // uzimam podatke iz input polja
            string assetTag = AssetTagTextBox.Text.Trim();
            string name = NameTextBox.Text.Trim();
            string category = CategoryTextBox.Text.Trim();
            string brand = BrandTextBox.Text.Trim();
            string model = ModelTextBox.Text.Trim();
            string serialNumber = SerialNumberTextBox.Text.Trim();
            string qrCode = QRCodeTextBox.Text.Trim();
            string status = ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString() ?? "Available";

            // osnovna validacija
            if (string.IsNullOrWhiteSpace(assetTag) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Asset Tag i Name su obavezni.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // provjera da li vec postoji aktivna oprema sa istim asset tagom
                bool assetTagExists = db.Equipment.Any(e => e.AssetTag == assetTag && e.IsActive);
                if (assetTagExists)
                {
                    MessageBox.Show("Oprema sa tim Asset Tag već postoji.");
                    return;
                }

                // pravljenje novog zapisa za opremu
                var equipment = new Equipment
                {
                    AssetTag = assetTag,
                    Name = name,
                    Category = category,
                    Brand = brand,
                    Model = model,
                    SerialNumber = serialNumber,
                    QRCode = qrCode,
                    Status = status,

                    // nova oprema je po defaultu aktivna
                    IsActive = true
                };

                db.Equipment.Add(equipment);
                db.SaveChanges();

                MessageBox.Show("Oprema je uspješno dodana.");

                // ciscenje forme i refresh liste
                ClearForm();
                LoadEquipment(SearchEquipmentTextBox.Text, GetSelectedStateFilter());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom spašavanja opreme:\n" + ex.Message);
            }
        }

        private void UpdateEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // prvo mora biti odabrana neka oprema
            if (_selectedEquipmentId == null)
            {
                MessageBox.Show("Molim prvo odaberite opremu iz tabele.");
                return;
            }

            // uzimam podatke iz forme
            string assetTag = AssetTagTextBox.Text.Trim();
            string name = NameTextBox.Text.Trim();
            string category = CategoryTextBox.Text.Trim();
            string brand = BrandTextBox.Text.Trim();
            string model = ModelTextBox.Text.Trim();
            string serialNumber = SerialNumberTextBox.Text.Trim();
            string qrCode = QRCodeTextBox.Text.Trim();
            string status = ((ComboBoxItem)StatusComboBox.SelectedItem).Content.ToString() ?? "Available";

            // osnovna validacija
            if (string.IsNullOrWhiteSpace(assetTag) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Asset Tag i Name su obavezni.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // provjera da li neka druga aktivna oprema vec koristi isti asset tag
                bool assetTagExists = db.Equipment.Any(e =>
                    e.AssetTag == assetTag &&
                    e.Id != _selectedEquipmentId.Value &&
                    e.IsActive);

                if (assetTagExists)
                {
                    MessageBox.Show("Druga oprema već koristi taj Asset Tag.");
                    return;
                }

                // trazim opremu koju mijenjam
                var equipment = db.Equipment.FirstOrDefault(e => e.Id == _selectedEquipmentId.Value);
                if (equipment == null)
                {
                    MessageBox.Show("Oprema nije pronađena.");
                    return;
                }

                // ako oprema ima aktivno zaduzenje, ne dozvoljavam da je rucno vratim na Available
                bool hasActiveAssignment = db.Assignments.Any(a =>
                    a.EquipmentId == equipment.Id && a.IsActive);

                if (hasActiveAssignment && status == "Available")
                {
                    MessageBox.Show("Oprema koja je trenutno zadužena ne može ručno biti postavljena na Available. Prvo izvršite razduženje.");
                    return;
                }

                // update podataka
                equipment.AssetTag = assetTag;
                equipment.Name = name;
                equipment.Category = category;
                equipment.Brand = brand;
                equipment.Model = model;
                equipment.SerialNumber = serialNumber;
                equipment.QRCode = qrCode;
                equipment.Status = status;

                db.SaveChanges();

                MessageBox.Show("Oprema je uspješno ažurirana.");

                // ciscenje forme i refresh liste
                ClearForm();
                LoadEquipment(SearchEquipmentTextBox.Text, GetSelectedStateFilter());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom ažuriranja opreme:\n" + ex.Message);
            }
        }

        private void DeleteEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // mora biti odabrana neka oprema iz tabele
            if (EquipmentDataGrid.SelectedItem is not Equipment selectedEquipment)
            {
                MessageBox.Show("Molim odaberite opremu iz tabele.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // trazim opremu u bazi
                var equipment = db.Equipment.FirstOrDefault(e => e.Id == selectedEquipment.Id);
                if (equipment == null)
                {
                    MessageBox.Show("Oprema nije pronađena.");
                    return;
                }

                // soft delete - ne brisem zapis nego samo gasim opremu
                equipment.IsActive = false;
                db.SaveChanges();

                MessageBox.Show("Oprema je deaktivirana.");

                // ciscenje forme i refresh liste
                ClearForm();
                LoadEquipment(SearchEquipmentTextBox.Text, GetSelectedStateFilter());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom deaktivacije opreme:\n" + ex.Message);
            }
        }

        private void ReactivateEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            // mora biti odabrana neka oprema iz tabele
            if (EquipmentDataGrid.SelectedItem is not Equipment selectedEquipment)
            {
                MessageBox.Show("Molim odaberite opremu iz tabele.");
                return;
            }

            try
            {
                using var db = new AppDbContext();

                // trazim opremu u bazi
                var equipment = db.Equipment.FirstOrDefault(e => e.Id == selectedEquipment.Id);
                if (equipment == null)
                {
                    MessageBox.Show("Oprema nije pronađena.");
                    return;
                }

                // ponovo aktiviram opremu
                equipment.IsActive = true;
                db.SaveChanges();

                MessageBox.Show("Oprema je reaktivirana.");

                // ciscenje forme i refresh liste
                ClearForm();
                LoadEquipment(SearchEquipmentTextBox.Text, GetSelectedStateFilter());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom reaktivacije opreme:\n" + ex.Message);
            }
        }

        private void ImportEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // biranje excel fajla za import opreme
                var openFileDialog = new OpenFileDialog
                {
                    Title = "Odaberite Excel fajl za import opreme",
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

                // preskacem prvi red jer je header
                var rows = worksheet.RowsUsed().Skip(1);

                using var db = new AppDbContext();

                foreach (var row in rows)
                {
                    // citanje podataka iz excel reda
                    string assetTag = row.Cell(1).GetValue<string>().Trim();
                    string name = row.Cell(2).GetValue<string>().Trim();
                    string category = row.Cell(3).GetValue<string>().Trim();
                    string brand = row.Cell(4).GetValue<string>().Trim();
                    string model = row.Cell(5).GetValue<string>().Trim();
                    string serialNumber = row.Cell(6).GetValue<string>().Trim();
                    string qrCode = row.Cell(7).GetValue<string>().Trim();
                    string status = row.Cell(8).GetValue<string>().Trim();

                    // ako fale obavezna polja, preskacem red
                    if (string.IsNullOrWhiteSpace(assetTag) || string.IsNullOrWhiteSpace(name))
                    {
                        skippedCount++;
                        continue;
                    }

                    // ako vec postoji aktivna oprema sa istim asset tagom, preskacem red
                    bool assetTagExists = db.Equipment.Any(e => e.AssetTag == assetTag && e.IsActive);
                    if (assetTagExists)
                    {
                        skippedCount++;
                        continue;
                    }

                    // ako status nije unesen, postavi Available
                    if (string.IsNullOrWhiteSpace(status))
                    {
                        status = "Available";
                    }

                    // dozvoljeni statusi
                    var validStatuses = new[] { "Available", "Assigned", "Broken", "In Service" };

                    // ako status nije ispravan, opet vrati na Available
                    if (!validStatuses.Contains(status))
                    {
                        status = "Available";
                    }

                    // pravljenje novog zapisa za opremu
                    var equipment = new Equipment
                    {
                        AssetTag = assetTag,
                        Name = name,
                        Category = category,
                        Brand = brand,
                        Model = model,
                        SerialNumber = serialNumber,
                        QRCode = qrCode,
                        Status = status,
                        IsActive = true
                    };

                    db.Equipment.Add(equipment);
                    importedCount++;
                }

                db.SaveChanges();

                MessageBox.Show(
                    $"Import završen.\n\nUvezeno: {importedCount}\nPreskočeno: {skippedCount}",
                    "Import opreme");

                // refresh liste nakon importa
                LoadEquipment(SearchEquipmentTextBox.Text, GetSelectedStateFilter());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom importa opreme:\n" + ex.Message);
            }
        }

        private static string EscapeCsv(string value)
        {
            // ako je vrijednost prazna, vrati prazno csv polje
            if (string.IsNullOrEmpty(value))
                return "\"\"";

            // escape navodnika radi ispravnog csv formata
            value = value.Replace("\"", "\"\"");

            return $"\"{value}\"";
        }

        private void ClearForm()
        {
            // reset odabrane opreme
            _selectedEquipmentId = null;

            // praznjenje input polja
            AssetTagTextBox.Text = string.Empty;
            NameTextBox.Text = string.Empty;
            CategoryTextBox.Text = string.Empty;
            BrandTextBox.Text = string.Empty;
            ModelTextBox.Text = string.Empty;
            SerialNumberTextBox.Text = string.Empty;
            QRCodeTextBox.Text = string.Empty;

            // vracanje default statusa
            StatusComboBox.SelectedIndex = 0;

            // sklanjanje selekcije iz tabele
            EquipmentDataGrid.SelectedItem = null;
        }
    }
}