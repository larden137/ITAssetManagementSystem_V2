using System.Windows;
using System.Windows.Controls;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class AdminDashboardPage : Page
    {
        public AdminDashboardPage()
        {
            InitializeComponent();

            UsersButton.Click += UsersButton_Click;
            EquipmentButton.Click += EquipmentButton_Click;
            AssignmentsButton.Click += AssignmentsButton_Click;
            ReturnsButton.Click += ReturnsButton_Click;
            HistoryButton.Click += HistoryButton_Click;
            LogoutButton.Click += LogoutButton_Click;
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new UsersPage());
        }

        private void EquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new EquipmentPage());
        }

        private void AssignmentsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AssignmentPage());
        }

        private void ReturnsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ReturnPage());
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AssignmentHistoryPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}