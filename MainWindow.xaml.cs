using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using GameCatalogue_KP.pages;

namespace GameCatalogue_KP
{
    public partial class MainWindow : Window
    {
        private bool _isDarkTheme = false;

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
            UpdateHeader();
        }

        #region Навигация

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            BtnBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

        public void NavigateByRole()
        {
            if (Lists.currentUser == null)
            {
                MainFrame.Navigate(new CataloguePage());
            }
            else
            {
                string roleName = Lists.currentUser.Roles.Name ?? "Пользователь";
                switch (roleName)
                {
                    case "Менеджер":
                        MainFrame.Navigate(new ModerationPage());
                        break;
                    case "Издатель":
                        MainFrame.Navigate(new MyGamesPage());
                        break;
                    default:
                        MainFrame.Navigate(new CataloguePage());
                        break;
                }
            }
            UpdateHeader();
        }

        #endregion

        #region Шапка и навигация по ролям

        public void UpdateHeader()
        {
            NavPanel.Children.Clear();

            if (Lists.currentUser == null)
            {
                AddNavButton("Каталог", Nav_Catalog_Click);
                AddNavButton("Войти", Nav_Login_Click);
            }
            else
            {
                string roleName = Lists.currentUser.Roles.Name ?? "Пользователь";

                switch (roleName)
                {
                    case "Менеджер":
                        AddNavButton("Модерация игр", Nav_Moderation_Click);
                        AddNavButton("Жалобы", Nav_Complaints_Click);
                        break;

                    case "Издатель":
                        AddNavButton("Каталог", Nav_Catalog_Click);
                        AddNavButton("Мои игры", Nav_MyGames_Click);
                        AddNavButton("Добавить игру", Nav_AddGame_Click);
                        break;

                    default:
                        AddNavButton("Каталог", Nav_Catalog_Click);
                        AddNavButton("Аккаунт", Nav_Account_Click);
                        break;
                }

                TextBlock nameBlock = new TextBlock
                {
                    Text = Lists.currentUser.Name ?? Lists.currentUser.Login,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(12, 0, 8, 0),
                    FontSize = 14,
                    Foreground = (System.Windows.Media.Brush)Application.Current.FindResource("TextBrush")
                };
                NavPanel.Children.Add(nameBlock);

                AddNavButton("Выйти", Logout_Click);
            }
        }

        private void AddNavButton(string text, RoutedEventHandler clickHandler)
        {
            Button btn = new Button
            {
                Content = text,
                Style = (Style)Application.Current.FindResource("SecondaryButton"),
                Margin = new Thickness(0, 0, 8, 0)
            };
            btn.Click += clickHandler;
            NavPanel.Children.Add(btn);
        }

        // Обработчики навигации
        private void Nav_Catalog_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CataloguePage());
        }

        private void Nav_Login_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage());
        }

        private void Nav_Moderation_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ModerationPage());
        }

        private void Nav_Complaints_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ComplaintsPage());
        }

        private void Nav_MyGames_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MyGamesPage());
        }

        private void Nav_AddGame_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AddGamePage());
        }

        private void Nav_Account_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AccountPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Lists.currentUser = null;
            MainFrame.Navigate(new LoginPage());
            UpdateHeader();
        }

        #endregion

        #region Тема

        private void BtnTheme_Click(object sender, RoutedEventArgs e)
        {
            _isDarkTheme = !_isDarkTheme;

            App.Current.Resources.MergedDictionaries.Clear();

            var dict = new ResourceDictionary();
            dict.Source = new Uri(
                _isDarkTheme ? "styles/DarkDictionary.xaml" : "styles/LightDictionary.xaml",
                UriKind.Relative);
            App.Current.Resources.MergedDictionaries.Add(dict);

            BtnTheme.Content = _isDarkTheme ? "☀️ Светлая" : "🌙 Тёмная";
        }

        #endregion
    }
}