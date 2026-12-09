using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using pr12.Models;
using pr12.Services;

namespace pr12.Pages
{
    public partial class GamePage : Page
    {
        private readonly GameEngine engine;
        private bool gameOverShown;

        public GamePage()
        {
            InitializeComponent();

            engine = new GameEngine();
            engine.Changed += Engine_Changed;

            LogList.ItemsSource = engine.Log;
            engine.Start();
            Refresh();
        }

        private void Engine_Changed()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (engine.State == GameState.GameOver)
            {
                if (!gameOverShown)
                {
                    gameOverShown = true;
                    NavigationService.Navigate(new GameOverPage(engine.Turn));
                }

                return;
            }

            FloorText.Text = "Этаж: " + engine.Turn;
            HealthText.Text = "Здоровье: " + engine.Player.Health + " / " + engine.Player.MaxHealth;
            WeaponText.Text = "Оружие: " + engine.Player.Weapon.Name;
            ArmorText.Text = "Доспех: " + engine.Player.Armor.Name;
            WeaponImage.Source = ImageLoader.Load(engine.Player.Weapon.ImageFile);
            ArmorImage.Source = ImageLoader.Load(engine.Player.Armor.ImageFile);
            InventoryText.Text =
                "Оружие: " + engine.Player.Weapon.ShortInfo + "\n" +
                "Доспех: " + engine.Player.Armor.ShortInfo;

            DefendButton.IsEnabled = engine.State == GameState.Combat;
            EnemiesPanel.Children.Clear();
            EnemiesPanel.Visibility = Visibility.Collapsed;
            ChestPanel.Visibility = Visibility.Collapsed;

            if (engine.State == GameState.Combat)
            {
                var alive = engine.Enemies.Where(e => e.IsAlive).ToList();

                if (alive.Count > 0)
                {
                    RoomImage.Source = ImageLoader.Load(alive[0].ImageFile);
                    RoomText.Text = "В комнате: " + string.Join(", ", alive.Select(e => e.Name));

                    foreach (Enemy enemy in alive)
                    {
                        EnemiesPanel.Children.Add(CreateEnemyCard(enemy));
                    }

                    EnemiesPanel.Visibility = Visibility.Visible;
                }
            }
            else if (engine.State == GameState.ItemChoice)
            {
                RoomImage.Source = ImageLoader.Load("chest.png");
                RoomText.Text = "Сундук";
                ChestItemImage.Source = ImageLoader.Load(engine.PendingItem.ImageFile);
                ChestText.Text = BuildComparison(engine.PendingItem);
                ChestPanel.Visibility = Visibility.Visible;
            }

            if (engine.Log.Count > 0)
            {
                LogList.ScrollIntoView(engine.Log[engine.Log.Count - 1]);
            }
        }

        private Border CreateEnemyCard(Enemy enemy)
        {
            var panel = new StackPanel { Margin = new Thickness(4) };

            panel.Children.Add(new Image
            {
                Source = ImageLoader.Load(enemy.ImageFile),
                Width = 72,
                Height = 72,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            panel.Children.Add(new TextBlock
            {
                Text = enemy.Name,
                FontWeight = FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                MaxWidth = 140,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            panel.Children.Add(new TextBlock
            {
                Text = "HP: " + enemy.Health + " / " + enemy.MaxHealth,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            var attackButton = new Button
            {
                Content = "Атаковать",
                Width = 110,
                Margin = new Thickness(0, 5, 0, 0),
                Tag = enemy
            };
            attackButton.Click += Attack_Click;
            panel.Children.Add(attackButton);

            return new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(5),
                Margin = new Thickness(5),
                Child = panel
            };
        }

        private string BuildComparison(Item item)
        {
            Item current = item.Type == ItemType.Weapon ? engine.Player.Weapon : engine.Player.Armor;
            string compare;

            if (item.Bonus > current.Bonus)
            {
                compare = "Новый предмет лучше на " + (item.Bonus - current.Bonus) + ".";
            }
            else if (item.Bonus < current.Bonus)
            {
                compare = "Новый предмет хуже на " + (current.Bonus - item.Bonus) + ".";
            }
            else
            {
                compare = "Характеристики такие же.";
            }

            return "В сундуке: " + item.ShortInfo + "\n" +
                   "Сейчас: " + current.ShortInfo + "\n" +
                   compare;
        }

        private void Attack_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var enemy = button == null ? null : button.Tag as Enemy;

            if (enemy != null)
            {
                engine.PlayerAttack(enemy);
            }
        }

        private void Defend_Click(object sender, RoutedEventArgs e)
        {
            engine.PlayerDefend();
        }

        private void Take_Click(object sender, RoutedEventArgs e)
        {
            engine.TakeItem();
        }

        private void Discard_Click(object sender, RoutedEventArgs e)
        {
            engine.DiscardItem();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StartPage());
        }
    }
}
