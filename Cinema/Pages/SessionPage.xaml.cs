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
        private void BuyTicket_Click(object sender, RoutedEventArgs e)
        {
            Session session = (Session)DataContext;

            Seat selectedSeat = null;

            foreach (Seat seat in session.Seats)
            {
                if (seat.IsSelected)
                {
                    selectedSeat = seat;
                    break;
                }
            }

            if (selectedSeat == null)
            {
                MessageBox.Show("Сначала выберите место!");
                return;
            }

            MessageBox.Show("Место выбрано! Можно оформлять билет.");
        }
    }
}