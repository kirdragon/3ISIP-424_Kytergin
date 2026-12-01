
using Cinema.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Cinema.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (email == "" || password == "")
            {
                MessageBox.Show("Введите email и пароль!");
                return;
            }

            User user = RegisterPage.Users.FirstOrDefault(
                u => u.Email == email && u.Password == password);

            if (user == null)
            {
                MessageBox.Show("Неверный email или пароль!");
                return;
            }

            MessageBox.Show("Добро пожаловать, " + user.Name + "!");
        }
    }
}
