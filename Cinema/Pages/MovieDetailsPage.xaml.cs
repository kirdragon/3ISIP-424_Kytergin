using Cinema.Models;
using System.Windows;
using System.Windows.Controls;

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
    }
}
