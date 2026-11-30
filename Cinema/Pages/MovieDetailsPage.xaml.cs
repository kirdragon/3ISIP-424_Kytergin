using System.Windows.Controls;
using Cinema.Models;

namespace Cinema.Pages
{
    public partial class MovieDetailsPage : Page
    {
        public MovieDetailsPage(Movie movie)
        {
            InitializeComponent();
            DataContext = movie;
        }
    }
}
