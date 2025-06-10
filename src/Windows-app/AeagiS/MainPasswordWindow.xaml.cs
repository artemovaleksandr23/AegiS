using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Linq;
using AeagiS.DTO;
using AeagiS.Models;
using AeagiS.Services;
using AeagiS;

namespace AegiS
{
    public partial class MainPasswordWindow : Window
    {
        private readonly ApiService _apiService;
        private ObservableCollection<VaultEntry> _entries = new ObservableCollection<VaultEntry>();
        private List<Device> _devices;
        private ObservableCollection<SyncQueue> _syncQueues = new ObservableCollection<SyncQueue>();
        public VaultEntry ResultEntry { get; private set; }

        public MainPasswordWindow()
        {
            InitializeComponent();

            _apiService = new ApiService(ApiConfig.BaseUrl, SessionManager.MasterKeyBase64);
            listBoxEntries.ItemsSource = _entries;
            dataGridSyncQueue.ItemsSource = _syncQueues;

            this.Loaded += MainPasswordWindow_Loaded;
        }


        private async void MainPasswordWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAllDataAsync();
        }

        private async Task LoadAllDataAsync()
        {
            Debug.WriteLine($"[MainPasswordWindow] Загружаем данные пользователя ID={SessionManager.CurrentUserId}");
            txtStatus.Text = "Загрузка данных с сервера...";

            try
            {
                long? selectedId = (listBoxEntries.SelectedItem as VaultEntry)?.Id;

                var loadedEntries = await _apiService.GetVaultEntriesByUserIdAsync(SessionManager.CurrentUserId);
                Debug.WriteLine($"[MainPasswordWindow] Получено {loadedEntries.Count} записей");

                _entries.Clear();

                foreach (var entry in loadedEntries)
                {
                    var decryptResponse = await _apiService.DecryptVaultPasswordAsync(entry.Id, SessionManager.MasterKeyBase64, entry.PasswordEncrypted ?? "");
                    entry.PasswordDecrypted = (decryptResponse != null && decryptResponse.Status.Equals("success", StringComparison.OrdinalIgnoreCase))
                        ? decryptResponse.Password
                        : "<Ошибка дешифровки>";
                    _entries.Add(entry);
                }

                listBoxEntries.ItemsSource = _entries;

                if (selectedId.HasValue)
                {
                    var selectedEntry = _entries.FirstOrDefault(e => e.Id == selectedId.Value);
                    if (selectedEntry != null)
                    {
                        listBoxEntries.SelectedItem = selectedEntry;
                    }
                }
                else if (_entries.Count > 0)
                {
                    listBoxEntries.SelectedIndex = 0;
                }

                _devices = await _apiService.GetDevicesByUserIdAsync(SessionManager.CurrentUserId);

                var syncQueueItems = await _apiService.GetSyncQueueByUserIdAsync(SessionManager.CurrentUserId);

                _syncQueues.Clear();
                foreach (var item in syncQueueItems)
                {
                    _syncQueues.Add(item);
                }


                txtStatus.Text = "Данные успешно загружены.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[MainPasswordWindow] Ошибка загрузки данных: " + ex.Message);
                txtStatus.Text = $"Ошибка при загрузке данных: {ex.Message}";
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void listBoxEntries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listBoxEntries.SelectedItem is VaultEntry selectedEntry)
            {
                txtUrl.Text = selectedEntry.Url ?? "";
                txtLogin.Text = selectedEntry.Username ?? "";
                txtPassword.Text = selectedEntry.PasswordDecrypted ?? "<нет пароля>";

                txtCreatedAt.Text = selectedEntry.CreatedAt.ToLocalTime().ToString("g");
                txtUpdatedAt.Text = selectedEntry.UpdatedAt.ToLocalTime().ToString("g");
                txtLastUsed.Text = selectedEntry.LastUsed.HasValue
                    ? selectedEntry.LastUsed.Value.ToLocalTime().ToString("g")
                    : "<не указано>";
            }
            else
            {
                txtUrl.Text = "";
                txtLogin.Text = "";
                txtPassword.Text = "";
                txtCreatedAt.Text = "";
                txtUpdatedAt.Text = "";
                txtLastUsed.Text = "";
            }
        }

        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new VaultEntryForm();
            if (addWindow.ShowDialog() == true)
            {
                var newEntry = addWindow.ResultEntry;

                AddOrUpdateSyncQueue(newEntry);

                await LoadAllDataAsync();
            }
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxEntries.SelectedItem is VaultEntry selectedEntry)
            {
                var editWindow = new VaultEntryForm(selectedEntry);
                if (editWindow.ShowDialog() == true)
                {
                    var updatedEntry = editWindow.ResultEntry;

                    AddOrUpdateSyncQueue(updatedEntry);

                    await LoadAllDataAsync();
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxEntries.SelectedItem is VaultEntry selectedEntry)
            {
                var result = MessageBox.Show($"Вы действительно хотите удалить запись \"{selectedEntry.Title}\"?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _apiService.DeleteVaultEntryAsync(selectedEntry.Id, SessionManager.CurrentUserId);

                        AddOrUpdateSyncQueueForDelete(selectedEntry);

                        MessageBox.Show("Запись успешно удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        await LoadAllDataAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении записи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadAllDataAsync();
        }

        private async void BtnSync_Click(object sender, RoutedEventArgs e)
        {
            await SyncAsync();
        }

        private List<SyncRequestItem> PrepareSyncRequestItems()
        {
            var filtered = _syncQueues
                .GroupBy(sq => sq.VaultEntry.Id)
                .Select(group =>
                    group.OrderBy(sq =>
                        sq.OperationType.Equals("INSERT", StringComparison.OrdinalIgnoreCase) ? 0 :
                        sq.OperationType.Equals("UPDATE", StringComparison.OrdinalIgnoreCase) ? 1 : 2
                    ).First()
                )
                .ToList();

            var syncItems = new List<SyncRequestItem>();

            foreach (var item in filtered)
            {
                try
                {
                    // Исправляем логику: если операция INSERT, но Id > 0, меняем на UPDATE
                    var operationTypeStr = item.OperationType;
                    if (operationTypeStr.Equals("INSERT", StringComparison.OrdinalIgnoreCase) && item.VaultEntry.Id > 0)
                    {
                        operationTypeStr = "UPDATE";
                        Debug.WriteLine($"[PrepareSyncRequestItems] Changed operation from INSERT to UPDATE for Id={item.VaultEntry.Id}");
                    }

                    var operationTypeEnum = (SyncRequestItem.OperationTypeEnum)Enum.Parse(typeof(SyncRequestItem.OperationTypeEnum), operationTypeStr, true);

                    var syncItem = new SyncRequestItem
                    {
                        OperationType = operationTypeEnum,
                        SyncStatus = item.SyncStatus,
                        VaultEntry = item.VaultEntry
                    };

                    syncItems.Add(syncItem);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[PrepareSyncRequestItems] Ошибка при обработке элемента: {ex.Message}");
                }
            }

            Debug.WriteLine($"[PrepareSyncRequestItems] Подготовлено {syncItems.Count} элементов после фильтрации");
            return syncItems;
        }


        private async Task SyncAsync()
        {
            try
            {
                var syncItems = PrepareSyncRequestItems();
                Debug.WriteLine($"[SyncAsync] SyncItems count = {syncItems.Count}");

                if (syncItems.Count == 0)
                {
                    MessageBox.Show("Нет элементов для синхронизации.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                await _apiService.SyncAsync(SessionManager.MasterKeyBase64, syncItems);

                MessageBox.Show("Синхронизация завершена успешно.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Обновляем статус или удаляем из локальной очереди синхронизации
                foreach (var syncedItem in syncItems)
                {
                    var syncQueueItem = _syncQueues.FirstOrDefault(sq => sq.VaultEntry.Id == syncedItem.VaultEntry.Id);
                    if (syncQueueItem != null)
                    {
                        // Вариант 1: обновляем статус
                        _syncQueues.Remove(syncQueueItem);
                        syncQueueItem.LastAttempt = DateTime.Now;

                        // Вариант 2: или удаляем из очереди, если больше не нужно
                        //_syncQueues.Remove(syncQueueItem);

                        Debug.WriteLine($"[SyncAsync] Обновлен статус синхронизации VaultEntryId={syncQueueItem.VaultEntry.Id}");
                    }
                }

                // Обновляем UI
                dataGridSyncQueue.Items.Refresh();

                await LoadAllDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при синхронизации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void BtnManageDevices_Click(object sender, RoutedEventArgs e)
        {
            var deviceManager = new DeviceManagerWindow(_apiService);
            deviceManager.Owner = this;
            deviceManager.ShowDialog();
        }

        private void OnSaveSuccess(VaultEntry entry)
        {
            ResultEntry = entry;
            DialogResult = true;
            Close();
        }

        private void AddOrUpdateSyncQueue(VaultEntry entry)
        {
            var existingSyncItem = _syncQueues.FirstOrDefault(sq => sq.VaultEntry.Id == entry.Id);

            if (existingSyncItem != null)
            {
                existingSyncItem.VaultEntry = entry;

                // Лог
                Debug.WriteLine($"[AddOrUpdateSyncQueue] Updating sync item: Id={entry.Id}, OperationType before={existingSyncItem.OperationType}");

                existingSyncItem.OperationType = entry.Id > 0 ? "UPDATE" : "INSERT";

                Debug.WriteLine($"[AddOrUpdateSyncQueue] OperationType after set to {existingSyncItem.OperationType}");

                existingSyncItem.SyncStatus = "PENDING";
                existingSyncItem.LastAttempt = null;
            }
            else
            {
                string operationType = entry.Id > 0 ? "UPDATE" : "INSERT";

                Debug.WriteLine($"[AddOrUpdateSyncQueue] Adding new sync item: Id={entry.Id}, OperationType={operationType}");

                var newSyncItem = new SyncQueue
                {
                    VaultEntry = entry,
                    OperationType = operationType,
                    SyncStatus = "PENDING",
                    LastAttempt = null,
                    CreatedAt = DateTime.Now,
                    User = new User { Id = SessionManager.CurrentUserId }
                };

                _syncQueues.Add(newSyncItem);
            }
        }



        private void AddOrUpdateSyncQueueForDelete(VaultEntry entry)
        {
            var existingSyncItem = _syncQueues.FirstOrDefault(sq => sq.VaultEntry.Id == entry.Id);

            if (existingSyncItem != null)
            {
                existingSyncItem.OperationType = "DELETE";
                existingSyncItem.SyncStatus = "PENDING";
                existingSyncItem.LastAttempt = null;
            }
            else
            {
                var newSyncItem = new SyncQueue
                {
                    VaultEntry = entry,
                    OperationType = "DELETE",
                    SyncStatus = "PENDING",
                    LastAttempt = null,
                    CreatedAt = DateTime.Now,
                    User = new User { Id = SessionManager.CurrentUserId }
                };

                _syncQueues.Add(newSyncItem);
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            // Находим предыдущее окно в коллекции открытых окон
            var previousWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

            if (previousWindow != null)
            {
                // Активируем предыдущее окно
                previousWindow.Activate();
            }
            else
            {
                // Если предыдущее окно не найдено, создаем новое
                previousWindow = new MainWindow();
                previousWindow.Show();
            }

            // Закрываем текущее окно
            this.Close();
        }
    }
}