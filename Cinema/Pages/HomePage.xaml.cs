using Cinema.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Cinema.Pages
{
    public partial class HomePage : Page
    {
        private List<Movie> movies = new List<Movie>();
        private ICollectionView moviesView;

        public HomePage()
        {
            InitializeComponent();

            movies = new List<Movie>
            {
                new Movie
                {
                    Name = "Погружение",
                    Rating = 8.7,
                    AgeRating = "3+",
                    Genre = "Фантастика, драма",
                    Description = "Команда исследователей отправляется на поиски нового дома для человечества.",
                    ImagePath = "/Images/faggot.jpg"
                },
                new Movie
                {
                    Name = "Зеленый слоник",
                    Rating = 9.9,
                    AgeRating = "0+",
                    Genre = "Драма",
                    Description = "История о дружбе и взрослении.",
                    ImagePath = "/Images/green_elephant.jpg"
                },
                new Movie
                {
                    Name = "Движуха",
                    Rating = 2.4,
                    AgeRating = "0+",
                    Genre = "Боевик",
                    Description = "В одной стране случился застой, и срочно понадобилась движуха.",
                    ImagePath = "/Images/dvijyha.jpg"
                },
                new Movie
                {
                    Name = "Чудеса Костромы",
                    Rating = 5.8,
                    AgeRating = "3+",
                    Genre = "Комедия",
                    Description = "Один не очень молодой человек ищет преключений с юными героями на неком сайте знакомств и делится с ними своим очень большим секретом",
                    ImagePath = "/Images/juri.jpg"
                },
                new Movie
                {
                    Name = "Любовь без границ",
                    Rating = 7.2,
                    AgeRating = "16+",
                    Genre = "Роман",
                    Description = "Судьба сводит любовную пару в необычном месте, но теперь им предстоит пройти через все трудности",
                    ImagePath = "/Images/love.jpg"
                },
                new Movie
                {
                    Name = "Мневники",
                    Rating = 6.4,
                    AgeRating = "16+",
                    Genre = "Роман",
                    Description = "У обычных людей жизнь как правило складывается как у всех, но у нашего героя она полна различных приключений, которые магическим образом связаны с числом 64",
                    ImagePath = "/Images/roma.jpg"
                },
                new Movie
                {
                    Name = "Остров веселья",
                    Rating = 1.3,
                    AgeRating = "0+",
                    Genre = "Путешествия",
                    Description = "Один бурятский мальчик жил самой обычной жизнь... Но его жизнь резко изменилась после того, как его нашел его троюродный дедушка финансист из Америки",
                    ImagePath = "/Images/baljid.jpg"
                },
                new Movie
                {
                    Name = "Пытка удовольствиями",
                    Rating = 8.5,
                    AgeRating = "0+",
                    Genre = "Комедия",
                    Description = "Все мы иногда оказываемся не в то время не в том месте, но то что сделал главный героем с его жертвой это уже слишком...",
                    ImagePath = "/Images/bo_sin.jpg"
                }
            };

            moviesView = CollectionViewSource.GetDefaultView(movies);
            MoviesList.ItemsSource = moviesView;
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortBox.SelectedItem == null)
                return;

            moviesView.SortDescriptions.Clear();

            string sortOption = ((ComboBoxItem)SortBox.SelectedItem).Content.ToString();

            if (sortOption == "По названию")
            {
                moviesView.SortDescriptions.Add(
                    new SortDescription("Name", ListSortDirection.Ascending));
            }
            else if (sortOption == "По рейтингу")
            {
                moviesView.SortDescriptions.Add(
                    new SortDescription("Rating", ListSortDirection.Descending));
            }
        }


        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLower();

            moviesView.Filter = item =>
            {
                Movie movie = (Movie)item;

                return movie.Name.ToLower().Contains(searchText);
            };
        }

        private void MovieCard_Click(object sender, MouseButtonEventArgs e)
        {
            Movie selectedMovie = (Movie)((FrameworkElement)sender).DataContext;

            NavigationService.Navigate(new MovieDetailsPage(selectedMovie));
        }

    }
}
