using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class ChangePassPage : Page
    {
        public ChangePassPage()
        {
            InitializeComponent();
        }

        private void ChangePass_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = OldPassBox.Password;
            string newPass = NewPassBox.Password;
            string confirmPass = ConfirmPassBox.Password;

            // 1. Проверка заполненности
            if (string.IsNullOrWhiteSpace(oldPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Проверка текущего пароля
            string oldHash = GetHash(oldPass);
            if (Lists.currentUser.PasswordHash != oldHash)
            {
                MessageBox.Show("Неверный текущий пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 3. Проверка длины нового пароля
            if (newPass.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 4. Совпадение паролей
            if (newPass != confirmPass)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 5. Новый пароль не должен совпадать со старым
            if (oldPass == newPass)
            {
                MessageBox.Show("Новый пароль совпадает с текущим", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 6. Сохраняем новый хеш
            Lists.currentUser.PasswordHash = GetHash(newPass);
            Core.Context.SaveChanges();

            MessageBox.Show("Пароль успешно изменён", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);

            NavigationService?.GoBack();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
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