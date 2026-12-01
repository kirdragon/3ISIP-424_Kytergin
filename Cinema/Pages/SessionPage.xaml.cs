using Cinema.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.Pages
{
    public partial class SessionPage : Page
    {
        public SessionPage(Session session)
        {
            InitializeComponent();

            DataContext = session;
        }
        private void BackButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        private void Seat_Click(object sender, MouseButtonEventArgs e)
        {
            Seat selectedSeat = (Seat)((FrameworkElement)sender).DataContext;

            if (selectedSeat.IsOccupied)
                return;

            selectedSeat.IsSelected = !selectedSeat.IsSelected;
        }
    }
}