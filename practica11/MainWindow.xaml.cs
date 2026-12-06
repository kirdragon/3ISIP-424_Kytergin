using System.Windows;
using System.Windows.Controls;
using practica11.Pages;

namespace practica11
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new HomePage());
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            switch (button.Tag as string)
            {
                case "components":
                    MainFrame.Navigate(new ComponentsPage());
                    break;
                case "build":
                    MainFrame.Navigate(new BuildPage());
                    break;
                case "saved":
                    MainFrame.Navigate(new SavedBuildsPage());
                    break;
                default:
                    MainFrame.Navigate(new HomePage());
                    break;
            }
        }
    }
}
