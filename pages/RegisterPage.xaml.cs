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
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace GameCatalogue_KP.pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string fullName = FullNameBox.Text.Trim();
            string password = PasswordBox.Password;
            string passwordConfirm = PasswordConfirmBox.Password;

            // 1. Проверка пустых полей
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Проверка логина: только латиница, цифры, подчёркивание
            if (!Regex.IsMatch(login, @"^[a-zA-Z0-9_]+$"))
            {
                MessageBox.Show("Логин должен содержать только латинские буквы, цифры и '_'",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 4. Проверка пароля: минимум 6 символов
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5. Совпадение паролей
            if (password != passwordConfirm)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 6. Проверка уникальности логина
            if (Core.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Такой логин уже занят", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 8. Получаем роль "Пользователь" по умолчанию
            var userRole = Core.Context.Roles
                .FirstOrDefault(r => r.Name == "Пользователь");

            if (userRole == null)
            {
                MessageBox.Show("Роль 'Пользователь' не найдена в БД", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 9. Создаём пользователя
            var newUser = new Users
            {
                Login = login,
                Name = fullName,
                PasswordHash = GetHash(password),
                RoleID = userRole.ID
            };

            Core.Context.Users.Add(newUser);
            Core.Context.SaveChanges();

            MessageBox.Show("Регистрация прошла успешно! Теперь войдите в систему.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Возврат на страницу входа
            NavigationService?.GoBack();
        }

        private void BackToLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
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