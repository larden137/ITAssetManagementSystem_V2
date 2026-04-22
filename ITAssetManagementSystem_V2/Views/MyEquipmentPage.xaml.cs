using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class MyEquipmentPage : Page
    {
        private readonly User _loggedInUser;

        public MyEquipmentPage(User loggedInUser)
        {
            InitializeComponent();

            _loggedInUser = loggedInUser;

            BackButton.Click += BackButton_Click;

            UserInfoTextBlock.Text = $"{_loggedInUser.FullName} ({_loggedInUser.Username})";
            LoadMyEquipment();
        }

        private void LoadMyEquipment()
        {
            using var db = new AppDbContext();

            var myAssignments = db.Assignments
                .Include(a => a.Equipment)
                .Where(a => a.UserId == _loggedInUser.Id && a.IsActive)
                .OrderByDescending(a => a.AssignedDate)
                .ToList();

            MyEquipmentDataGrid.ItemsSource = myAssignments;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new UserDashboardPage(_loggedInUser));
        }
    }
}