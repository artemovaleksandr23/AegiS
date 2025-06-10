using System;
using System.Windows;
using AeagiS.DTO;
using AeagiS.Models;
using AeagiS.Services;

namespace AeagiS
{
    public partial class CreatePassword : Window
    {
        private readonly ApiService _apiService = new ApiService(ApiConfig.BaseUrl);

        public CreatePassword()
        {
            InitializeComponent();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var entry = new VaultEntry
                {
                    Title = ((System.Windows.Controls.TextBox)FindName("TitleTextBox"))?.Text,
                    Username = ((System.Windows.Controls.TextBox)FindName("UsernameTextBox"))?.Text,
                    PasswordEncryptedBase64 = null, // не задаём, сервер сам зашифрует
                    Url = ((System.Windows.Controls.TextBox)FindName("UrlTextBox"))?.Text,
                    Notes = ((System.Windows.Controls.TextBox)FindName("NotesTextBox"))?.Text,
                };

                var request = new VaultRequest
                {
                    Entry = entry,
                    MasterKeyBase64 = null, // можно убрать или передавать null, если не нужен
                    Password = ((System.Windows.Controls.TextBox)FindName("PasswordTextBox"))?.Text
                };

                var result = await _apiService.CreateVaultEntryAsync(request);

                if (result != null)
                {
                    MessageBox.Show("Данные успешно сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}