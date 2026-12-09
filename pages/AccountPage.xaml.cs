using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
            LoadProfile();
            LoadCollections();
        }

        private void LoadProfile()
        {
            if (Lists.currentUser == null) return;

            var user = Lists.currentUser;
            NameText.Text = user.Name ?? "—";
            LoginText.Text = user.Login ?? "—";
            RoleText.Text = user.Roles?.Name ?? "—";

            // Любимый жанр
            if (user.FavoriteGenreId.HasValue)
            {
                var genre = Core.Context.Tags
                    .FirstOrDefault(t => t.ID == user.FavoriteGenreId.Value);
                FavoriteGenreText.Text = genre?.Name ?? "Не указан";
            }
            else
            {
                FavoriteGenreText.Text = "Не указан";
            }

            // Любимый издатель
            if (user.FavoritePublisherId.HasValue)
            {
                var publisher = Core.Context.Publishers
                    .FirstOrDefault(p => p.ID == user.FavoritePublisherId.Value);
                FavoritePublisherText.Text = publisher?.Name ?? "Не указан";
            }
            else
            {
                FavoritePublisherText.Text = "Не указан";
            }
        }

        private void LoadCollections()
        {
            if (Lists.currentUser == null) return;

            var collections = Core.Context.Collections
                .Where(c => c.UserID == Lists.currentUser.ID)
                .ToList();

            var list = collections.Select(c => new
            {
                c.ID,
                c.Name,
                c.Description,
                GameCount = Core.Context.CollectionGames
                    .Count(cg => cg.CollectionID == c.ID)
            }).ToList();

            CollectionsList.ItemsSource = list;
        }

        private void CreateCollection_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Новая коллекция",
                Width = 450,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow
            };

            var nameBox = new TextBox
            {
                Style = (Style)Application.Current.FindResource("MainTextBox"),
                Margin = new Thickness(10)
            };

            var descBox = new TextBox
            {
                Style = (Style)Application.Current.FindResource("MainTextBox"),
                Margin = new Thickness(10),
                Height = 80,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true
            };

            var btnOk = new Button
            {
                Content = "Создать",
                Style = (Style)Application.Current.FindResource("MainButton"),
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = "Название:",
                Style = (Style)Application.Current.FindResource("Label"),
                Margin = new Thickness(10, 10, 10, 0)
            });
            stack.Children.Add(nameBox);
            stack.Children.Add(new TextBlock
            {
                Text = "Описание (необязательно):",
                Style = (Style)Application.Current.FindResource("Label"),
                Margin = new Thickness(10, 10, 10, 0)
            });
            stack.Children.Add(descBox);
            stack.Children.Add(btnOk);
            window.Content = stack;

            btnOk.Click += (s, ev) =>
            {
                string name = nameBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите название коллекции");
                    return;
                }

                Core.Context.Collections.Add(new Collections
                {
                    Name = name,
                    Description = descBox.Text.Trim(),
                    UserID = Lists.currentUser.ID,
                    IsPublic = true,
                    CreatedAt = DateTime.Now
                });
                Core.Context.SaveChanges();

                MessageBox.Show("Коллекция создана");
                window.Close();
                LoadCollections();
            };

            window.ShowDialog();
        }

        private void DeleteCollection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int colId)
            {
                var result = MessageBox.Show(
                    "Удалить коллекцию?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Удаляем игры из коллекции
                    var games = Core.Context.CollectionGames
                        .Where(cg => cg.CollectionID == colId)
                        .ToList();
                    Core.Context.CollectionGames.RemoveRange(games);

                    // Удаляем коллекцию
                    var collection = Core.Context.Collections
                        .FirstOrDefault(c => c.ID == colId);
                    if (collection != null)
                    {
                        Core.Context.Collections.Remove(collection);
                        Core.Context.SaveChanges();
                        LoadCollections();
                    }
                }
            }
        }

        private void ChangePass_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Смена пароля",
                Width = 400,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow
            };

            var oldPass = new PasswordBox
            {
                Style = (Style)Application.Current.FindResource("MainPasswordBox"),
                Margin = new Thickness(10)
            };

            var newPass = new PasswordBox
            {
                Style = (Style)Application.Current.FindResource("MainPasswordBox"),
                Margin = new Thickness(10)
            };

            var confirmPass = new PasswordBox
            {
                Style = (Style)Application.Current.FindResource("MainPasswordBox"),
                Margin = new Thickness(10)
            };

            var btnOk = new Button
            {
                Content = "Сменить",
                Style = (Style)Application.Current.FindResource("MainButton"),
                Margin = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = "Текущий пароль:",
                Style = (Style)Application.Current.FindResource("Label"),
                Margin = new Thickness(10, 10, 10, 0)
            });
            stack.Children.Add(oldPass);
            stack.Children.Add(new TextBlock
            {
                Text = "Новый пароль:",
                Style = (Style)Application.Current.FindResource("Label"),
                Margin = new Thickness(10, 10, 10, 0)
            });
            stack.Children.Add(newPass);
            stack.Children.Add(new TextBlock
            {
                Text = "Повторите новый пароль:",
                Style = (Style)Application.Current.FindResource("Label"),
                Margin = new Thickness(10, 10, 10, 0)
            });
            stack.Children.Add(confirmPass);
            stack.Children.Add(btnOk);
            window.Content = stack;

            btnOk.Click += (s, ev) =>
            {
                string oldHash = GetHash(oldPass.Password);
                string newHash = GetHash(newPass.Password);

                if (Lists.currentUser.PasswordHash != oldHash)
                {
                    MessageBox.Show("Неверный текущий пароль");
                    return;
                }

                if (newPass.Password.Length < 6)
                {
                    MessageBox.Show("Пароль должен содержать минимум 6 символов");
                    return;
                }

                if (newPass.Password != confirmPass.Password)
                {
                    MessageBox.Show("Пароли не совпадают");
                    return;
                }

                Lists.currentUser.PasswordHash = newHash;
                Core.Context.SaveChanges();

                MessageBox.Show("Пароль изменён");
                window.Close();
            };

            window.ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Lists.currentUser = null;
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.UpdateHeader();
            NavigationService?.Navigate(new LoginPage());
        }

        private string GetHash(string input)
        {
            using (SHA1 sha = SHA1.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}