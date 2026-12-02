using Cinema.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.Pages
{
    public partial class MovieDetailsPage : Page
    {
        public MovieDetailsPage(Movie movie)
        {
            InitializeComponent();
            DataContext = movie;
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void SessionCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                MessageBox.Show("Для покупки билетов необходимо войти в аккаунт!");
                return;
            }

            Session selectedSession = (Session)((FrameworkElement)sender).DataContext;
            Movie selectedMovie = (Movie)DataContext;

            NavigationService.Navigate(new SessionPage(selectedSession, selectedMovie.Name));
        }
    }
}
