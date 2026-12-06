using System.Windows;
using System.Windows.Controls;

namespace practica11.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ComponentsPage());
        }

        private void Saved_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SavedBuildsPage());
        }
    }
}
