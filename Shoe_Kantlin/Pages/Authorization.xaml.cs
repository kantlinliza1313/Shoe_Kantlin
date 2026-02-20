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
using System.Data.Entity;
using Shoe_Kantlin.Models;

namespace Shoe_Kantlin.Pages
{
    public partial class Authorization : Page
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password?.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = Helper.Helper.GetContext();
                var user = context.Authorization
                    .Include(a => a.Role)
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    NavigateByRole(user);
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль. Попробуйте снова.",
                                    "Ошибка входа",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}",
                                "Критическая ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigateToGuest();
        }

        private void NavigateByRole(Shoe_Kantlin.Models.Authorization user)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            switch (user.Role?.ID_Role)
            {
                case 1:
                    mainWindow.MainContent.Navigate(new AdminPages());
                    break;
                case 2:
                    mainWindow.MainContent.Navigate(new ManagerPages());
                    break;
                case 3:
                    mainWindow.MainContent.Navigate(new ClientPages());
                    break;
                default:
                    NavigateToGuest();
                    break;
            }
        }

        private void NavigateToGuest()
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.MainContent.Navigate(new ClientPages());
        }
    }
}