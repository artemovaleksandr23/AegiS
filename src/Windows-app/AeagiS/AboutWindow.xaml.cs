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
    /// Логика взаимодействия для AboutWindow.xaml
    /// </summary>
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Находим предыдущее окно в коллекции открытых окон
            var previousWindow = Application.Current.Windows.OfType<The_most_important_window>().FirstOrDefault();

            if (previousWindow != null)
            {
                // Активируем предыдущее окно
                previousWindow.Activate();
            }
            else
            {
                // Если предыдущее окно не найдено, создаем новое
                previousWindow = new The_most_important_window();
                previousWindow.Show();
            }

            // Закрываем текущее окно
            this.Close();
        }
    }
}
