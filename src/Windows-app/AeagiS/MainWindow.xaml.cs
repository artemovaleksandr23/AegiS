using AeagiS.Services;  // ApiConfig
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AeagiS
{
    public partial class MainWindow : Window
    {
        private readonly Color activeColor = (Color)ColorConverter.ConvertFromString("#FF7A7A7A");
        private readonly Color inactiveColor = (Color)ColorConverter.ConvertFromString("#FF595858");
        private readonly Color hoverColor = (Color)ColorConverter.ConvertFromString("#FF888888");

        private readonly HttpClient _httpClient = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();
            SetActivePanel(isLoginActive: true);
        }

        private void SetActivePanel(bool isLoginActive)
        {
            FirstButton.Background = new SolidColorBrush(isLoginActive ? activeColor : inactiveColor);
            SecondButton.Background = new SolidColorBrush(isLoginActive ? inactiveColor : activeColor);

            LoginStackPanel.Visibility = isLoginActive ? Visibility.Visible : Visibility.Collapsed;
            RegLoginStackPanel.Visibility = isLoginActive ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Button_Click(object sender, RoutedEventArgs e) => SetActivePanel(false);
        private void Button_Click_1(object sender, RoutedEventArgs e) => SetActivePanel(true);

        private void LoginButton_MouseEnter(object sender, MouseEventArgs e) =>
            FirstButton.Background = new SolidColorBrush(hoverColor);

        private void LoginButton_MouseLeave(object sender, MouseEventArgs e) =>
            FirstButton.Background = new SolidColorBrush(LoginStackPanel.Visibility == Visibility.Visible ? activeColor : inactiveColor);

        private void RegisterButton_MouseEnter(object sender, MouseEventArgs e) =>
            SecondButton.Background = new SolidColorBrush(hoverColor);

        private void RegisterButton_MouseLeave(object sender, MouseEventArgs e) =>
            SecondButton.Background = new SolidColorBrush(RegLoginStackPanel.Visibility == Visibility.Visible ? activeColor : inactiveColor);

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginInput.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите email и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string requestUrl = ApiConfig.BaseUrl + "/api/auth/login";

            var loginData = new
            {
                email = email,
                plainPassword = password
            };

            string json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(responseBody);

                    if (dict != null && dict.TryGetValue("masterKeyBase64", out string masterKey))
                    {
                        var mainWindowPass = new MainPasswordWindow(masterKey);
                        mainWindowPass.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось получить мастер-ключ из ответа сервера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show($"Ошибка входа: {responseBody}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string email = RegInput.Text;
            string password = RegPasswordInput.Password;
            string confirm = DoubleRegPasswordInput.Password;

            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string requestUrl = ApiConfig.BaseUrl + "/api/auth/register";

                var registerData = new
                {
                    username = email,
                    email = email,
                    plainPassword = password
                };

                string json = JsonSerializer.Serialize(registerData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    SetActivePanel(isLoginActive: true);
                }
                else
                {
                    MessageBox.Show($"Ошибка регистрации: {response.StatusCode}\n{responseBody}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
