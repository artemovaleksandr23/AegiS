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
    /// Логика взаимодействия для SplashScreen.xaml
    /// </summary>
    public partial class SplashScreen : Window
    {
        public SplashScreen()
        {
            InitializeComponent();
            string videoPath = @"\\wsl.localhost\Ubuntu\home\mortem\Projects\aegis\src\Windows-app\AeagiS\Resources";
            MediaPlayer.Source = new Uri(videoPath, UriKind.RelativeOrAbsolute);

            MediaPlayer.Play();
        }
        private void MediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
