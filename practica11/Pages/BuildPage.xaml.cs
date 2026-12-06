using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using practica11.Models;
using practica11.Services;

namespace practica11.Pages
{
    public partial class BuildPage : Page
    {
        public BuildPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Refresh();
        }

        private void Refresh()
        {
            var lines = BuildService.Current
                .Select(p => new BuildLine(p))
                .ToList();

            BuildList.ItemsSource = lines;
            EmptyText.Visibility = lines.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            TotalText.Text = string.Format("{0:N0} ₽", BuildService.Total);
            SaveButton.IsEnabled = BuildService.Count > 0;

            List<string> errors = CompatibilityService.Check(BuildService.Current);
            WarningsList.ItemsSource = errors;

            if (errors.Count == 0)
            {
                CompatOkText.Visibility = BuildService.Count == 0
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }
            else
            {
                CompatOkText.Visibility = Visibility.Collapsed;
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var part = button == null ? null : button.Tag as basepart_;
            if (part == null) return;

            BuildService.Remove(part.id);
            Refresh();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            BuildService.Clear();
            SaveStatus.Text = string.Empty;
            Refresh();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text == null ? string.Empty : NameBox.Text.Trim();
            string author = AuthorBox.Text == null ? string.Empty : AuthorBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Укажите название сборки.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Укажите автора сборки.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                AuthorBox.Focus();
                return;
            }

            List<string> errors = CompatibilityService.Check(BuildService.Current);
            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "Сборку нельзя сохранить, пока есть проблемы совместимости:\n\n" +
                    string.Join("\n", errors),
                    "Проверка совместимости",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                BuildService.Save(name, author);
                MessageBox.Show("Сборка сохранена.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new SavedBuildsPage());
            }
            catch (Exception ex)
            {
                SaveStatus.Text = "Не удалось сохранить сборку.";
                MessageBox.Show(
                    "Не удалось сохранить сборку:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
