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
using System.Windows.Shapes;

namespace AeagiS
{
    /// <summary>
    /// Логика взаимодействия для The_most_important_window.xaml
    /// </summary>
    public partial class The_most_important_window : Window
    {
        public The_most_important_window()
        {
            InitializeComponent();
        }

        private void DocumentationButton_Click(object sender, RoutedEventArgs e)
        {
            // Находим предыдущее окно в коллекции открытых окон
            var previousWindow = Application.Current.Windows.OfType<AboutWindow>().FirstOrDefault();

            if (previousWindow != null)
            {
                // Активируем предыдущее окно
                previousWindow.Activate();
            }
            else
            {
                // Если предыдущее окно не найдено, создаем новое
                previousWindow = new AboutWindow();
                previousWindow.Show();
            }

            // Закрываем текущее окно
            this.Close();
        }

        private void StartUsingButton_Click(object sender, RoutedEventArgs e)
        {
            // Находим предыдущее окно в коллекции открытых окон
            var previousWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            if (previousWindow != null)
            {
                // Активируем предыдущее окно
                previousWindow.Activate();
            }
            else
            {
                // Если предыдущее окно не найдено, создаем новое
                previousWindow = new MainWindow();
                previousWindow.Show();
            }

            // Закрываем текущее окно
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
