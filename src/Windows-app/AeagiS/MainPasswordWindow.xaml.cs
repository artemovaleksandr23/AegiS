using System.Windows;

namespace AeagiS
{
    public partial class MainPasswordWindow : Window
    {
        private readonly string _masterKeyBase64;
        private bool _isShown = false;

        public MainPasswordWindow(string masterKeyBase64)
        {
            InitializeComponent();
            _masterKeyBase64 = masterKeyBase64;
            HideMasterKey();
        }

        private void ToggleMasterKeyButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isShown) HideMasterKey();
            else ShowMasterKey();
        }

        private void ShowMasterKey()
        {
            MasterKeyTextBox.Text = _masterKeyBase64;
            ToggleMasterKeyButton.Content = "Скрыть";
            _isShown = true;
        }

        private void HideMasterKey()
        {
            MasterKeyTextBox.Text = new string('*', _masterKeyBase64.Length);
            ToggleMasterKeyButton.Content = "Показать";
            _isShown = false;
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(_masterKeyBase64);
            MessageBox.Show("Мастер-ключ скопирован.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}