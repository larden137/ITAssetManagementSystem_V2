using System.Windows;
using System.Windows.Controls;
using ITAssetManagementSystem_V2.Models;

namespace ITAssetManagementSystem_V2.Views
{
    public partial class UserDashboardPage : Page
    {
        private readonly User _loggedInUser;

        public UserDashboardPage(User loggedInUser)
        {
            InitializeComponent();

            _loggedInUser = loggedInUser;

            WelcomeTextBlock.Text = $"Dobrodošli, {_loggedInUser.FullName}";
            MyEquipmentButton.Click += MyEquipmentButton_Click;
            LogoutButton.Click += LogoutButton_Click;
        }

        private void MyEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new MyEquipmentPage(_loggedInUser));
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}