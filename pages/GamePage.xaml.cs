using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class GamePage : Page
    {
        private int _gameId;
        private int _selectedRating = 0;

        public GamePage(int gameId)
        {
            InitializeComponent();
            _gameId = gameId;
            LoadGame();
        }

        private void LoadGame()
        {
            var game = Core.Context.Games.FirstOrDefault(g => g.ID == _gameId);
            if (game == null)
            {
                MessageBox.Show("Игра не найдена");
                NavigationService?.GoBack();
                return;
            }

            // Основная информация
            TitleText.Text = game.Name;
            DescText.Text = game.Description ?? "Описание отсутствует";
            ReleaseText.Text = game.ReleaseDate.ToString("dd.MM.yyyy") ?? "Дата не указана";

            // Издатель
            var publisher = Core.Context.Publishers.FirstOrDefault(p => p.ID == game.PublisherID);
            PublisherText.Text = publisher != null ? "Издатель: " + publisher.Name : "Издатель не указан";

            // Теги
            var tags = Core.Context.GameTags
                .Where(gt => gt.GameID == _gameId)
                .Join(Core.Context.Tags, gt => gt.TagID, t => t.ID, (gt, t) => t.Name)
                .ToList();
            TagsText.Text = tags.Count > 0 ? "Жанры: " + string.Join(", ", tags) : "Жанры не указаны";

            // Обложка (если есть URL)
            if (!string.IsNullOrEmpty(game.Cover))
            {
                try
                {
                    CoverImage.Source = new System.Windows.Media.Imaging.BitmapImage(
                        new Uri(game.Cover, UriKind.Absolute));
                }
                catch
                {
                    // Если картинка не загрузилась — оставляем пустой
                }
            }

            // Рейтинг (средний по одобренным отзывам)
            var reviews = Core.Context.Reviews
                .Where(r => r.GameID == _gameId && r.IsApproved == true)
                .ToList();

            double avgRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0;
            RatingText.Text = avgRating.ToString("0.0");

            // Список отзывов
            ReviewsList.ItemsSource = reviews.Select(r => new
            {
                UserName = Core.Context.Users.FirstOrDefault(u => u.ID == r.UserID)?.Name ?? "Аноним",
                Text = r.Comment ?? "",
                Rating = r.Rating,
                Date = r.CreatedAt
            }).ToList();
        }

        // Выбор звёзд
        private void Star_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag?.ToString(), out int rating))
            {
                _selectedRating = rating;

                // Подсветка выбранных звёзд
                foreach (Button star in StarsPanel.Children)
                {
                    if (int.TryParse(star.Tag?.ToString(), out int starRating))
                    {
                        star.Foreground = starRating <= rating
                            ? System.Windows.Media.Brushes.Gold
                            : System.Windows.Media.Brushes.Gray;
                    }
                }
            }
        }

        // Показать форму отзыва
        private void BtnAddReview_Click(object sender, RoutedEventArgs e)
        {
            if (Lists.currentUser == null)
            {
                MessageBox.Show("Войдите в систему, чтобы оставить отзыв");
                return;
            }

            // Проверка: уже оставлял отзыв?
            var existing = Core.Context.Reviews
                .FirstOrDefault(r => r.GameID == _gameId && r.UserID == Lists.currentUser.ID);

            if (existing != null)
            {
                MessageBox.Show("Вы уже оставили отзыв на эту игру");
                return;
            }

            ReviewForm.Visibility = ReviewForm.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        // Отправить отзыв
        private void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedRating < 1 || _selectedRating > 5)
            {
                MessageBox.Show("Выберите оценку от 1 до 5 звёзд");
                return;
            }

            string text = ReviewTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введите текст отзыва");
                return;
            }

            Core.Context.Reviews.Add(new Reviews
            {
                GameID = _gameId,
                UserID = Lists.currentUser.ID,
                Rating = _selectedRating,
                Comment = text,
                CreatedAt = DateTime.Now,
                IsApproved = true
            });
            Core.Context.SaveChanges();

            MessageBox.Show("Отзыв добавлен");
            ReviewForm.Visibility = Visibility.Collapsed;
            ReviewTextBox.Text = "";
            _selectedRating = 0;

            // Сброс подсветки звёзд
            foreach (Button star in StarsPanel.Children)
            {
                star.Foreground = System.Windows.Media.Brushes.Gray;
            }

            LoadGame(); // обновляем рейтинг и список
        }

        // В коллекцию
        private void BtnAddToCollection_Click(object sender, RoutedEventArgs e)
        {
            if (Lists.currentUser == null)
            {
                MessageBox.Show("Войдите в систему");
                return;
            }

            var collections = Core.Context.Collections
                .Where(c => c.UserID == Lists.currentUser.ID)
                .ToList();

            if (collections.Count == 0)
            {
                MessageBox.Show("У вас нет коллекций. Создайте коллекцию в профиле.");
                return;
            }

            // Простой выбор через ComboBox в MessageBox
            var window = new Window
            {
                Title = "Выберите коллекцию",
                Width = 400,
                Height = 250,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow
            };

            var combo = new ComboBox { Margin = new Thickness(10) };
            foreach (var col in collections)
            {
                combo.Items.Add(new ComboBoxItem { Content = col.Name, Tag = col.ID });
            }
            combo.SelectedIndex = 0;

            var btnOk = new Button
            {
                Content = "Добавить",
                Style = (Style)Application.Current.FindResource("MainButton"),
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = "Коллекция:", Margin = new Thickness(10, 10, 10, 0) });
            stack.Children.Add(combo);
            stack.Children.Add(btnOk);
            window.Content = stack;

            btnOk.Click += (s, ev) =>
            {
                var selected = combo.SelectedItem as ComboBoxItem;
                if (selected == null) return;

                int colId = (int)selected.Tag;

                // Проверка: уже в коллекции?
                var exists = Core.Context.CollectionGames
                    .Any(cg => cg.CollectionID == colId && cg.GameID == _gameId);

                if (exists)
                {
                    MessageBox.Show("Игра уже в этой коллекции");
                    return;
                }

                Core.Context.CollectionGames.Add(new CollectionGames
                {
                    CollectionID = colId,
                    GameID = _gameId
                });
                Core.Context.SaveChanges();

                MessageBox.Show("Игра добавлена в коллекцию");
                window.Close();
            };

            window.ShowDialog();
        }

        // Жалоба
        private void BtnComplain_Click(object sender, RoutedEventArgs e)
        {
            if (Lists.currentUser == null)
            {
                MessageBox.Show("Войдите в систему");
                return;
            }

            var window = new Window
            {
                Title = "Жалоба на игру",
                Width = 450,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow
            };

            var textBox = new TextBox
            {
                Style = (Style)Application.Current.FindResource("MainTextBox"),
                Margin = new Thickness(10),
                Height = 100,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true
            };

            var btnSend = new Button
            {
                Content = "Отправить жалобу",
                Style = (Style)Application.Current.FindResource("MainButton"),
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = "Опишите проблему:",
                Margin = new Thickness(10, 10, 10, 5)
            });
            stack.Children.Add(textBox);
            stack.Children.Add(btnSend);
            window.Content = stack;

            btnSend.Click += (s, ev) =>
            {
                string reason = textBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(reason))
                {
                    MessageBox.Show("Укажите причину жалобы");
                    return;
                }

                Core.Context.Complaints.Add(new Complaints
                {
                    UserID = Lists.currentUser.ID,
                    GameID = _gameId,
                    Reason = reason,
                    StatusID = 1, // Новая
                    CreatedAt = DateTime.Now
                });
                Core.Context.SaveChanges();

                MessageBox.Show("Жалоба отправлена модератору");
                window.Close();
            };

            window.ShowDialog();
        }
    }
}