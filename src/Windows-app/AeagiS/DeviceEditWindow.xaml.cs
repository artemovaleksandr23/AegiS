using System;
using System.Windows;
using AeagiS.DTO;
using AeagiS.Models;
using AeagiS.Services;

namespace AegiS
{
    public partial class DeviceEditWindow : Window
    {
        private readonly ApiService _apiService;
        private Device _device;

        public DeviceEditWindow(Device device, ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;

            _device = device ?? new Device
            {
                UserId = SessionManager.CurrentUserId,
                CreatedAt = DateTime.Now
            };

            txtDeviceName.Text = _device.DeviceName ?? "";
            txtDeviceToken.Text = _device.DeviceToken ?? "";
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _device.DeviceName = txtDeviceName.Text.Trim();
            _device.DeviceToken = txtDeviceToken.Text.Trim();

            if (string.IsNullOrEmpty(_device.DeviceName) || string.IsNullOrEmpty(_device.DeviceToken))
            {
                MessageBox.Show("Поля \"Имя устройства\" и \"Токен устройства\" обязательны.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_device.Id == 0)
                {
                    var created = await _apiService.CreateDeviceAsync(_device);
                    if (created != null)
                    {
                        DialogResult = true;
                        Close();
                    }
                }
                else
                {
                    await _apiService.UpdateDeviceAsync(_device.Id, _device);
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения устройства: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
