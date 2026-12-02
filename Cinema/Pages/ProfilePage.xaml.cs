
using Cinema.Models;
using System.Windows;
using System.Windows.Controls;

namespace Cinema.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();

            if (CurrentUser.User == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!");
                return;
            }

            DataContext = CurrentUser.User;
        }
    }
}
