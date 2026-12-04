using System.Linq;
using System.Windows;
using System.Windows.Controls;
using practica11;

namespace practica11.Pages
{
    public partial class ComponentsPage : Page
    {
        private readonly ComponentService componentService = new ComponentService();

        public ComponentsPage()
        {
            InitializeComponent();
            LoadManufacturers();
            LoadComponents();
        }

        private void LoadComponents()
        {
            ComponentsGrid.ItemsSource = componentService.GetAllComponents();
        }

        private void LoadManufacturers()
        {
            var manufacturers = componentService.GetManufacturers().ToList();

            manufacturers.Insert(0, new manufacturer_
            {
                id = 0,
                name = "Все производители"
            });

            ManufacturerFilter.ItemsSource = manufacturers;
            ManufacturerFilter.SelectedIndex = 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text;

            var components = componentService.SearchComponents(searchText);

            if (ManufacturerFilter.SelectedValue != null &&
                (int)ManufacturerFilter.SelectedValue != 0)
            {
                int manufacturerId = (int)ManufacturerFilter.SelectedValue;

                components = components
                    .Where(c => c.manufacturerid == manufacturerId)
                    .ToList();
            }

            ComponentsGrid.ItemsSource = components;
        }

        private void ManufacturerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ManufacturerFilter.SelectedValue == null)
                return;

            int manufacturerId = (int)ManufacturerFilter.SelectedValue;

            var components = componentService.SearchComponents(SearchBox.Text);

            if (manufacturerId != 0)
            {
                components = components
                    .Where(c => c.manufacturerid == manufacturerId)
                    .ToList();
            }

            ComponentsGrid.ItemsSource = components;
        }
    }
}