using Cinema.Models;
using System.Windows.Controls;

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
    }
}