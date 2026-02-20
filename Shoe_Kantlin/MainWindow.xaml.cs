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

namespace Shoe_Kantlin
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Navigate(new Pages.Authorization());
        }

        private void MainContent_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainContent.CanGoBack)
                btnBack.Visibility = Visibility.Visible; // Показываем кнопку, если есть куда возвращаться
            else
                btnBack.Visibility = Visibility.Hidden; // Скрываем кнопку, если история навигации пуста

        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainContent.GoBack();
        }
    }
}
