using Cinema.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cinema.Pages
{
    public partial class SessionPage : Page
    {
        private string movieName;
        public SessionPage(Session session, string movieName)
        {
            InitializeComponent();

            DataContext = session;
            this.movieName = movieName;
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

            Ticket ticket = new Ticket
            {
                MovieName = movieName,
                SessionDateTime = session.DateTime,
                Hall = session.Hall,
                Row = selectedSeat.Row,
                SeatNumber = selectedSeat.Number,
                Price = session.Price
            };

            MessageBox.Show(
                $"Билет оформлен!\n\n" +
                $"Фильм: {ticket.MovieName}\n" +
                $"Дата: {ticket.SessionDateTime:dd.MM.yyyy HH:mm}\n" +
                $"Зал: {ticket.Hall}\n" +
                $"Ряд: {ticket.Row}\n" +
                $"Место: {ticket.SeatNumber}\n" +
                $"Цена: {ticket.Price} ₽");
            selectedSeat.IsOccupied = true;
            selectedSeat.IsSelected = false;
        }
    }
}