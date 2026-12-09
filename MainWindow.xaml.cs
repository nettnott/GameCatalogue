using GameCatalogue_KP.pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GameCatalogue_KP
{
    public partial class MainWindow : Window
    {
        private bool _isDarkTheme = false;

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new pages.LoginPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            BtnBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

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

        private void BtnAccount_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new pages.AccountPage());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Lists.currentUser = null;
            MainFrame.Navigate(new pages.LoginPage());
            UpdateHeader();
        }

        /// <summary>
        /// Вызывать после успешного входа, чтобы показать кнопки аккаунта/выхода
        /// </summary>
        public void UpdateHeader()
        {
            bool loggedIn = Lists.currentUser != null;
            BtnAccount.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
            BtnLogout.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}