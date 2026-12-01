using Cinema.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Cinema.Pages
{
    public partial class RegisterPage : Page
    {
        public static List<User> Users = new List<User>();

        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (name == "" || email == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (Users.Any(u => u.Email == email))
            {
                MessageBox.Show("Пользователь с таким email уже существует!");
                return;
            }

            User newUser = new User
            {
                Id = Users.Count + 1,
                Name = name,
                Email = email,
                Password = password
            };

            Users.Add(newUser);

            MessageBox.Show("Регистрация прошла успешно!");

            NameTextBox.Clear();
            EmailTextBox.Clear();
            PasswordBox.Clear();
            ConfirmPasswordBox.Clear();
        }
    }
}