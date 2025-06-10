using AeagiS.DTO;
using AeagiS.Models;
using AeagiS.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace AeagiS
{
    public partial class VaultEntryForm : Window
    {
        private readonly ApiService _apiService;
        private VaultEntry _entry;
        private bool _isEditMode;

        // Свойство для доступа к VaultRequest снаружи
        public VaultRequest VaultRequest { get; private set; }

        // Дополнительное свойство для удобного получения VaultEntry
        public VaultEntry ResultEntry => VaultRequest?.Entry;

        public VaultEntryForm(VaultEntry entry = null)
        {
            InitializeComponent();

            Console.WriteLine($"[VaultEntryForm] MasterKeyBase64 = '{SessionManager.MasterKeyBase64}'");

            _apiService = new ApiService(ApiConfig.BaseUrl, SessionManager.MasterKeyBase64);

            if (entry == null)
            {
                _isEditMode = false;
                Console.WriteLine("[VaultEntryForm] Создание новой записи");
                MessageBox.Show("Создание новой записи", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                _isEditMode = true;
                _entry = entry;
                Console.WriteLine($"[VaultEntryForm] Редактирование записи ID={_entry.Id}");
                MessageBox.Show($"Редактирование записи ID={_entry.Id}", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadEntryData();
            }
        }

        private void LoadEntryData()
        {
            TitleTextBox.Text = _entry.Title;
            UsernameTextBox.Text = _entry.Username;
            UrlTextBox.Text = _entry.Url;
            NotesTextBox.Text = _entry.Notes;
            PasswordInput.Password = _entry.PasswordDecrypted ?? "";
        }

        private SyncQueueRequest CreateSyncQueueRequest(long vaultEntryId, OperationType operationType)
        {
            return new SyncQueueRequest
            {
                UserId = SessionManager.CurrentUserId,
                VaultEntryId = vaultEntryId,
                OperationType = operationType,
                SyncStatus = SyncStatus.PENDING
            };
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            BtnSave.IsEnabled = false;

            Console.WriteLine(_isEditMode
                ? $"[VaultEntryForm] Сохранение изменений записи ID={_entry.Id}"
                : "[VaultEntryForm] Сохранение новой записи");

            string plainPassword = PasswordInput.Password;

            try
            {
                if (_isEditMode)
                {
                    _entry.Title = TitleTextBox.Text;
                    _entry.Username = UsernameTextBox.Text;
                    _entry.Url = UrlTextBox.Text;
                    _entry.Notes = NotesTextBox.Text;

                    var vaultRequest = new VaultRequest
                    {
                        Entry = _entry,
                        Password = plainPassword,
                        MasterKeyBase64 = SessionManager.MasterKeyBase64
                    };

                    VaultRequest = vaultRequest;

                    await _apiService.UpdateVaultEntryAsync(_entry.Id, vaultRequest);
                    Console.WriteLine("[VaultEntryForm] Запись успешно обновлена");

                    // Добавляем SyncQueue на UPDATE
                    var syncRequest = CreateSyncQueueRequest(_entry.Id, OperationType.UPDATE);
                    await _apiService.CreateSyncQueueItemAsync(syncRequest);
                }
                else
                {
                    var newEntry = new VaultEntry
                    {
                        User = new User { Id = SessionManager.CurrentUserId },
                        Title = TitleTextBox.Text,
                        Username = UsernameTextBox.Text,
                        Url = UrlTextBox.Text,
                        Notes = NotesTextBox.Text
                    };


                    newEntry.Id = 0; // обнуляем Id

                    var vaultRequest = new VaultRequest
                    {
                        Entry = newEntry,
                        Password = plainPassword,
                        MasterKeyBase64 = SessionManager.MasterKeyBase64
                    };

                    VaultRequest = vaultRequest;

                    var createdEntry = await _apiService.CreateVaultEntryAsync(vaultRequest);
                    if (createdEntry == null)
                    {
                        MessageBox.Show("Не удалось создать запись на сервере.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        BtnSave.IsEnabled = true;
                        return;
                    }
                    Console.WriteLine($"[VaultEntryForm] Новая запись успешно создана, Id={createdEntry.Id}");

                    // Добавляем SyncQueue на INSERT
                    var syncRequest = CreateSyncQueueRequest(createdEntry.Id, OperationType.INSERT);

                    try
                    {
                        await _apiService.CreateSyncQueueItemAsync(syncRequest);
                        Console.WriteLine("[VaultEntryForm] SyncQueue item успешно создан.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("[VaultEntryForm] Ошибка при создании SyncQueue item: " + ex.Message);
                    }
                }

                MessageBox.Show("Сохранено успешно.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[VaultEntryForm] Ошибка при сохранении записи: " + ex.Message);
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                BtnSave.IsEnabled = true;
            }
        }

        private void NotesTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Можно оставить пустым или добавить логику
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("[VaultEntryForm] Отмена сохранения записи");
            MessageBox.Show("Сохранение отменено.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = false;
            Close();
        }
    }
}
