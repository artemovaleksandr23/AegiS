using AeagiS.Models;
using AeagiS.Services;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace AeagiS
{
    public partial class AddVaultEntryWindow : Window
    {
        private readonly HttpClient _httpClient = new HttpClient();

        // Важно! Мастер-ключ должен быть доступен для шифрования
        private readonly byte[] _masterKey;

        public AddVaultEntryWindow(byte[] masterKey)
        {
            InitializeComponent();
            _masterKey = masterKey;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text.Trim();
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string url = UrlTextBox.Text.Trim();
            string notes = NotesTextBox.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Название, Имя пользователя и Пароль обязательны для заполнения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Шифруем пароль с помощью мастер-ключа (реализуй свой метод)
                byte[] encryptedPassword = CryptoUtils.EncryptPassword(password, _masterKey);
                string passwordEncryptedBase64 = Convert.ToBase64String(encryptedPassword);

                var newEntry = new VaultEntryDto
                {
                    Title = title,
                    Username = username,
                    PasswordEncryptedBase64 = passwordEncryptedBase64,
                    Url = url,
                    Notes = notes,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                string requestUrl = ApiConfig.BaseUrl + "/api/vault/entries";

                string json = JsonSerializer.Serialize(newEntry);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Запись успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show($"Ошибка при сохранении: {response.StatusCode}\n{responseBody}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}