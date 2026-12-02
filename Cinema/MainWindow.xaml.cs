using Cinema.Models;
using System.Windows;
using System.Windows.Navigation;

namespace Cinema
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new Cinema.Pages.HomePage());
        }
        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Cinema.Pages.HomePage());
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Cinema.Pages.RegisterPage());
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Cinema.Pages.LoginPage());
        }
        public void UpdateAuthButtons()
        {
            if (CurrentUser.User != null)
            {
                LoginButton.Visibility = Visibility.Collapsed;
                LogoutButton.Visibility = Visibility.Visible;
                ProfileButton.Visibility = Visibility.Visible;
            }
            else
            {
                LoginButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Collapsed;
                ProfileButton.Visibility = Visibility.Collapsed;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.User = null;

            UpdateAuthButtons();

            MessageBox.Show("Вы вышли из аккаунта!");

            MainFrame.Navigate(new Cinema.Pages.HomePage());
        }
        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Cinema.Pages.ProfilePage());
        }
    }
}
