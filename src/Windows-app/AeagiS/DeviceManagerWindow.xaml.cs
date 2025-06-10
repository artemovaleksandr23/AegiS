using System;
using System.Collections.ObjectModel;
using System.Windows;
using AeagiS.DTO;
using AeagiS.Models;
using AeagiS.Services;

namespace AegiS
{
    public partial class DeviceManagerWindow : Window
    {
        private readonly ApiService _apiService;
        private ObservableCollection<Device> _devices;

        public DeviceManagerWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            _devices = new ObservableCollection<Device>();
            listBoxDevices.ItemsSource = _devices;
            LoadDevicesAsync();
        }

        private async void LoadDevicesAsync()
        {
            try
            {
                var devices = await _apiService.GetDevicesByUserIdAsync(SessionManager.CurrentUserId);
                _devices.Clear();
                foreach (var d in devices)
                    _devices.Add(d);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки устройств: " + ex.Message);
            }
        }

        private void listBoxDevices_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Можно обработать выделение устройства (например, показать детали)
        }

        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new DeviceEditWindow(null, _apiService); // Окно создания нового устройства
            if (window.ShowDialog() == true)
            {
                LoadDevicesAsync();
            }
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxDevices.SelectedItem is Device selectedDevice)
            {
                var window = new DeviceEditWindow(selectedDevice, _apiService);
                if (window.ShowDialog() == true)
                {
                    LoadDevicesAsync();
                }
            }
            else
            {
                MessageBox.Show("Выберите устройство для редактирования");
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxDevices.SelectedItem is Device selectedDevice)
            {
                var res = MessageBox.Show($"Удалить устройство \"{selectedDevice.DeviceName}\"?", "Подтверждение", MessageBoxButton.YesNo);
                if (res == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _apiService.DeleteDeviceAsync(selectedDevice.Id);
                        LoadDevicesAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите устройство для удаления");
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadDevicesAsync();
        }
    }
}
