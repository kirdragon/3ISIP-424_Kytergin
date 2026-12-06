using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using practica11.Models;
using practica11.Services;

namespace practica11.Pages
{
    public partial class SavedBuildsPage : Page
    {
        private List<SavedBuildItem> builds;

        public SavedBuildsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadBuilds();
        }

        private void LoadBuilds()
        {
            try
            {
                builds = BuildService.GetSavedBuilds();
                BuildsList.ItemsSource = builds;

                bool hasBuilds = builds != null && builds.Count > 0;
                NoBuildsText.Visibility = hasBuilds ? Visibility.Collapsed : Visibility.Visible;

                if (hasBuilds)
                {
                    BuildsList.SelectedIndex = 0;
                }
                else
                {
                    ShowDetails(null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить сохранённые сборки:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BuildsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowDetails(BuildsList.SelectedItem as SavedBuildItem);
        }

        private void ShowDetails(SavedBuildItem item)
        {
            if (item == null)
            {
                DetailTitle.Text = "Выберите сборку";
                DetailAuthor.Text = string.Empty;
                DetailTotal.Text = "0 ₽";
                PartsList.ItemsSource = null;
                return;
            }

            DetailTitle.Text = item.Name;
            DetailAuthor.Text = "Автор: " + item.Author;
            DetailTotal.Text = string.Format("{0:N0} ₽", item.Total);
            PartsList.ItemsSource = item.Parts
                .Select(p => new BuildLine(p))
                .ToList();
        }
    }
}
