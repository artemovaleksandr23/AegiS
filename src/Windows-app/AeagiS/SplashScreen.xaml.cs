using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using LibVLCSharp.Shared;
using LibVLCSharp.WPF;

namespace AeagiS
{
    public partial class SplashScreen : Window
    {
        private readonly LibVLC _libVlc;
        private Media? _media;
        private bool _isClosing;

        public SplashScreen()
        {
            // Инициализация LibVLC в UI-потоке
            Core.Initialize();
            _libVlc = new LibVLC("--no-osd", "--quiet");

            InitializeComponent();
            Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                string videoPath = FindVideoFile();
                if (videoPath != null)
                {
                    PlayVideo(videoPath);
                }
                else
                {
                    SafeShowMainWindow();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки видео: {ex.Message}");
                SafeShowMainWindow();
            }
        }

        private string? FindVideoFile()
        {
            var paths = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "1_2.mp4"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "1_2.mp4")
            };

            foreach (var path in paths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }
            return null;
        }

        private void PlayVideo(string path)
        {
            _media = new Media(_libVlc, path);
            MediaPlayer.MediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVlc)
            {
                EnableHardwareDecoding = true,
                EnableKeyInput = false,
                EnableMouseInput = false
            };

            MediaPlayer.MediaPlayer.EndReached += (s, e) =>
                Dispatcher.BeginInvoke(new Action(SafeShowMainWindow), DispatcherPriority.Background);

            MediaPlayer.MediaPlayer.Play(_media);
        }

        private void SafeShowMainWindow()
        {
            if (_isClosing) return;

            _isClosing = true;
            var mainWindow = new The_most_important_window();

            // Даем время на инициализацию нового окна
            Dispatcher.BeginInvoke(new Action(() =>
            {
                mainWindow.Show();
                Close();
            }), DispatcherPriority.ApplicationIdle);
        }

        protected override void OnClosed(EventArgs e)
        {
            _isClosing = true;

            // Очистка в правильном порядке
            if (MediaPlayer.MediaPlayer != null)
            {
                MediaPlayer.MediaPlayer.Stop();
                MediaPlayer.MediaPlayer.Dispose();
            }

            _media?.Dispose();
            _libVlc?.Dispose();

            base.OnClosed(e);

            // Принудительный сбор мусора для освобождения ресурсов
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}