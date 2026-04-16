using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace PM01_522_Medvedeva.Pages
{
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void Auth_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTxtBx.Text) ||
                string.IsNullOrWhiteSpace(PasswPassBx.Password))
            {
                MessageBox.Show(
                    "Введите логин и пароль.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                string login = LoginTxtBx.Text.Trim().ToLower();
                string password = PasswPassBx.Password.Trim();

                Users appUser = Core.Context.Users.FirstOrDefault(u =>
                    u.Login.ToLower() == login &&
                    u.Password == password);

                if (appUser == null)
                {
                    MessageBox.Show(
                        "Пользователь с такими данными не найден.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                Core.AppUser = appUser;
                NavigationService.Navigate(new ProductPage());
            }
            catch (EntityException)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных. Проверьте строку подключения и доступность SQL Server.",
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Ошибка SQL Server. Проверьте, что база user07 существует и сервер запущен.",
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Неожиданная ошибка: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Core.AppUser = null;
                NavigationService.Navigate(new ProductPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть главное меню: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductPage());
        }
    }
}