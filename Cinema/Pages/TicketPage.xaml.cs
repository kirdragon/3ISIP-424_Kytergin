using Cinema.Models;
using System.Windows;
using System.Windows.Controls;

namespace Cinema.Pages
{
    public partial class TicketPage : Page
    {
        private Seat selectedSeat;

        public TicketPage(Ticket ticket, Seat seat)
        {
            InitializeComponent();

            DataContext = ticket;
            selectedSeat = seat;
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            selectedSeat.IsOccupied = true;
            selectedSeat.IsSelected = false;
            CurrentUser.User.Tickets.Add((Ticket)DataContext);

            MessageBox.Show("Покупка успешно оформлена!");

            NavigationService.Navigate(new HomePage());
        }
    }
}   