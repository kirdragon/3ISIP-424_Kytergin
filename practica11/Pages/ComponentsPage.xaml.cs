using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using practica11.Models;
using practica11.Services;

namespace practica11.Pages
{
    public partial class ComponentsPage : Page
    {
        private readonly ComponentService componentService = new ComponentService();
        private bool loading;
        private bool initialized;

        public ComponentsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (initialized) return;
            initialized = true;

            LoadFilters();
            LoadComponents();
        }

        private void LoadFilters()
        {
            loading = true;

            var manufacturers = componentService.GetManufacturers();
            manufacturers.Insert(0, new manufacturer_ { id = 0, name = "Все производители" });
            ManufacturerFilter.ItemsSource = manufacturers;
            ManufacturerFilter.SelectedIndex = 0;

            var types = componentService.GetPartTypes();
            types.Insert(0, new parttype_ { id = 0, name = "Все типы" });
            TypeFilter.ItemsSource = types;
            TypeFilter.SelectedIndex = 0;

            loading = false;
        }

        private void LoadComponents()
        {
            string search = SearchBox.Text;
            int manufacturerId = ManufacturerFilter.SelectedValue == null
                ? 0
                : System.Convert.ToInt32(ManufacturerFilter.SelectedValue);
            int partTypeId = TypeFilter.SelectedValue == null
                ? 0
                : System.Convert.ToInt32(TypeFilter.SelectedValue);

            List<basepart_> parts = componentService.GetComponents(search, manufacturerId, partTypeId);

            ComponentsGrid.ItemsSource = parts
                .Select(p => new ComponentItem { Part = p })
                .ToList();
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (loading || !initialized) return;
            LoadComponents();
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (loading || !initialized) return;
            LoadComponents();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            loading = true;
            SearchBox.Text = string.Empty;
            ManufacturerFilter.SelectedIndex = 0;
            TypeFilter.SelectedIndex = 0;
            loading = false;

            LoadComponents();
            StatusText.Text = string.Empty;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var part = button.Tag as basepart_;
            if (part == null) return;

            string message;
            bool added = BuildService.Add(part, out message);

            StatusText.Text = message;
            StatusText.Foreground = added
                ? (Brush)FindResource("Success")
                : (Brush)FindResource("Danger");
        }
    }
}
