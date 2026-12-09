using System.Windows;
using System.Windows.Controls;

namespace pr12.Pages
{
    public partial class GameOverPage : Page
    {
        private readonly int turns;

        public GameOverPage(int turns)
        {
            InitializeComponent();
            this.turns = turns;
            InfoText.Text = "Вы продержались до этажа " + turns + ".";
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StartPage());
        }
    }
}
