using System.Windows;
using ITAssetManagementSystem_V2.Data;
using ITAssetManagementSystem_V2.Views;

namespace ITAssetManagementSystem_V2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DbInitializer.Initialize();

            MainFrame.Navigate(new LoginPage());
        }
    }
}