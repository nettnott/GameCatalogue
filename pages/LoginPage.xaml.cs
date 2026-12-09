using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace GameCatalogue_KP.pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            // Проверка пустых полей
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните логин и пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Хешируем введённый пароль
            string hash = GetHash(password);

            // Ищем пользователя
            var user = Core.Context.Users
                .FirstOrDefault(u => u.Login == login && u.PasswordHash == hash);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Сохраняем текущего пользователя
            Lists.currentUser = user;

            // Обновляем шапку главного окна
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.UpdateHeader();

            // Переходим в зависимости от роли
            string roleName = user.Roles?.Name ?? "Пользователь";
            if (roleName == "Менеджер")
                mainWindow?.MainFrame.Navigate(new ModerationPage());
            else if (roleName == "Издатель")
                mainWindow?.MainFrame.Navigate(new MyGamesPage());
            else
                mainWindow?.MainFrame.Navigate(new CataloguePage());
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }

        /// <summary>
        /// Хеширование пароля через SHA-1 (как в прошлой работе)
        /// </summary>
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

        private void ChangePass_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePassPage());
        }
    }
}