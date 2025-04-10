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
            LoadVideo();
        }
        private void LoadVideo()
        {
            try
            {
                // Способ 1: Относительный путь (рекомендуется)
                string videoPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Resources",
                    "1_2.mp4");

                // Способ 2: Если добавили как ресурс
                // string videoPath = "pack://application:,,,/Resources/1_2.mp4";

                if (System.IO.File.Exists(videoPath))
                {
                    MediaPlayer.Source = new Uri(videoPath, UriKind.RelativeOrAbsolute);
                    MediaPlayer.Play();
                }
                else
                {
                    ShowMainWindow(); // Если видео не найдено
                }
            }
            catch
            {
                ShowMainWindow(); // При ошибках загрузки
            }
        }
        private void MediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            ShowMainWindow();
        }

        private void ShowMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
