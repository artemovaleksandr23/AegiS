using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AeagiS.DTO;
using AeagiS.Models;
using Newtonsoft.Json.Linq;
using System.Text.Json.Serialization;


namespace AeagiS.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        private string? _masterKeyBase64;

        private readonly string _baseUrl;

        public ApiService(string baseUrl, string? masterKeyBase64 = null)
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };

            _jsonOptions.Converters.Add(new JsonStringEnumConverter());

            if (!string.IsNullOrEmpty(masterKeyBase64))
            {
                SetMasterKey(masterKeyBase64);
            }
        }

        public void SetMasterKey(string masterKey)
        {
            _masterKeyBase64 = masterKey;
            if (_httpClient.DefaultRequestHeaders.Contains("X-Master-Key"))
                _httpClient.DefaultRequestHeaders.Remove("X-Master-Key");
            _httpClient.DefaultRequestHeaders.Add("X-Master-Key", masterKey);

            Console.WriteLine($"[ApiService] SetMasterKey: X-Master-Key = {masterKey}");
        }

        // ======================
        // UserController методы
        // ======================

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/users").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetAllUsersAsync failed: {response.StatusCode}");
                    return new List<User>();
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<List<User>>(json, _jsonOptions) ?? new List<User>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetAllUsersAsync exception: {ex}");
                return new List<User>();
            }
        }

        public async Task<User?> GetUserByIdAsync(long id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/users/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetUserByIdAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<User>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetUserByIdAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<User?> RegisterUserAsync(User user)
        {
            try
            {
                var json = JsonSerializer.Serialize(user, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/users/register", content).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"RegisterUserAsync failed: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<User>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"RegisterUserAsync exception: {ex}");
                return null;
            }
        }

        public async Task<User?> UpdateUserAsync(long id, User updatedUser)
        {
            try
            {
                updatedUser.Id = id;
                var json = JsonSerializer.Serialize(updatedUser, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/users/{id}", content).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"UpdateUserAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<User>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"UpdateUserAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<bool> DeleteUserAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/users/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"DeleteUserAsync failed for id={id}: {response.StatusCode}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"DeleteUserAsync exception for id={id}: {ex}");
                return false;
            }
        }

        // ======================
        // SyncQueueController методы
        // ======================

        public async Task<SyncQueue?> CreateSyncQueueAsync(SyncQueue syncQueue)
        {
            try
            {
                var json = JsonSerializer.Serialize(syncQueue, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, "/api/sync-queue");
                request.Content = content;

                // ✅ Добавляем заголовок с мастер-ключом
                request.Headers.Add("X-Master-Key", _masterKeyBase64);

                var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"CreateSyncQueueAsync failed: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<SyncQueue>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"CreateSyncQueueAsync exception: {ex}");
                return null;
            }
        }


        public async Task<SyncQueue?> GetSyncQueueByIdAsync(long id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/sync-queue/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetSyncQueueByIdAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<SyncQueue>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetSyncQueueByIdAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<SyncQueue?> UpdateSyncQueueAsync(long id, SyncQueue updatedSyncQueue)
        {
            try
            {
                updatedSyncQueue.Id = id;
                var json = JsonSerializer.Serialize(updatedSyncQueue, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/sync-queue/{id}", content).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"UpdateSyncQueueAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<SyncQueue>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"UpdateSyncQueueAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<bool> DeleteSyncQueueAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/sync-queue/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"DeleteSyncQueueAsync failed for id={id}: {response.StatusCode}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"DeleteSyncQueueAsync exception for id={id}: {ex}");
                return false;
            }
        }

        public async Task<List<SyncQueue>> GetSyncQueueByUserIdAsync(long userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/sync-queue/user/{userId}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetSyncQueueByUserIdAsync failed for userId={userId}: {response.StatusCode}");
                    return new List<SyncQueue>();
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<List<SyncQueue>>(json, _jsonOptions) ?? new List<SyncQueue>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetSyncQueueByUserIdAsync exception for userId={userId}: {ex}");
                return new List<SyncQueue>();
            }
        }

        // ======================
        // SyncController методы
        // ======================

        public async Task SyncAsync(string base64MasterKey, List<SyncRequestItem> requestItems)
        {
            try
            {
                var json = JsonSerializer.Serialize(requestItems, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Удаляем и заново добавляем заголовок X-Master-Key
                _httpClient.DefaultRequestHeaders.Remove("X-Master-Key");
                _httpClient.DefaultRequestHeaders.Add("X-Master-Key", base64MasterKey);

                var response = await _httpClient.PostAsync("/api/sync", content).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    Debug.WriteLine($"[SyncAsync] Server returned error: {response.StatusCode} - {error}");
                    throw new Exception($"Sync failed: {response.StatusCode} {error}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"SyncAsync failed: {ex}");
                throw;
            }
        }

        public async Task SyncSingleAsync(SyncQueueRequest request)
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/sync-queue", content).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Sync failed: {response.StatusCode}");
            }
        }

        public async Task CreateSyncQueueItemAsync(SyncQueueRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(_masterKeyBase64))
                {
                    Console.WriteLine("[ApiService] Ошибка: masterKey не установлен.");
                    throw new InvalidOperationException("Master key is missing.");
                }

                Console.WriteLine($"[ApiService] Создание SyncQueueItem для VaultEntryId={request.VaultEntryId}, Op={request.OperationType}");

                string json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Добавляем заголовок X-Master-Key
                _httpClient.DefaultRequestHeaders.Remove("X-Master-Key");
                _httpClient.DefaultRequestHeaders.Add("X-Master-Key", _masterKeyBase64);

                // Отправляем POST запрос на правильный URL
                var response = await _httpClient.PostAsync("/api/sync-queue", content);

                string responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[ApiService] SyncQueue ответ: {(int)response.StatusCode} {response.ReasonPhrase}");
                Console.WriteLine($"[ApiService] Ответ сервера: {responseBody}");

                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException hre)
            {
                Console.WriteLine("[ApiService] HttpRequestException при SyncQueue: " + hre.Message);
                throw;
            }
        }



        // ======================
        // DeviceController методы
        // ======================

        public async Task<Device?> CreateDeviceAsync(Device device)
        {
            try
            {
                var json = JsonSerializer.Serialize(device, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/devices", content).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"CreateDeviceAsync failed: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<Device>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"CreateDeviceAsync exception: {ex}");
                return null;
            }
        }

        public async Task<Device?> GetDeviceByIdAsync(long id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/devices/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetDeviceByIdAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<Device>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetDeviceByIdAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<Device?> UpdateDeviceAsync(long id, Device device)
        {
            try
            {
                device.Id = id;
                var json = JsonSerializer.Serialize(device, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/devices/{id}", content).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"UpdateDeviceAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<Device>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"UpdateDeviceAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<bool> DeleteDeviceAsync(long id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/devices/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"DeleteDeviceAsync failed for id={id}: {response.StatusCode}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"DeleteDeviceAsync exception for id={id}: {ex}");
                return false;
            }
        }

        public async Task<List<Device>> GetDevicesByUserIdAsync(long userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/devices/user/{userId}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetDevicesByUserIdAsync failed for userId={userId}: {response.StatusCode}");
                    return new List<Device>();
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<List<Device>>(json, _jsonOptions) ?? new List<Device>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetDevicesByUserIdAsync exception for userId={userId}: {ex}");
                return new List<Device>();
            }
        }

        // ======================
        // VaultEntryController методы
        // ======================

        public async Task<VaultEntry?> CreateVaultEntryAsync(VaultRequest vaultRequest)
        {
            try
            {
                var json = JsonSerializer.Serialize(vaultRequest, _jsonOptions);
                Console.WriteLine($"[CreateVaultEntryAsync] Sending JSON:\n{json}");

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/api/vault", content).ConfigureAwait(false);

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                Console.WriteLine($"[CreateVaultEntryAsync] StatusCode: {response.StatusCode}");
                Console.WriteLine($"[CreateVaultEntryAsync] Response body:\n{respJson}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"[CreateVaultEntryAsync] Failed with status: {response.StatusCode}");
                    return null;
                }

                return JsonSerializer.Deserialize<VaultEntry>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[CreateVaultEntryAsync] Exception: {ex}");
                return null;
            }
        }

        public async Task<VaultEntry?> GetVaultEntryByIdAsync(long id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/vault/{id}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetVaultEntryByIdAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<VaultEntry>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetVaultEntryByIdAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<VaultEntry?> UpdateVaultEntryAsync(long id, VaultRequest vaultRequest)
        {
            try
            {
                var json = JsonSerializer.Serialize(vaultRequest, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/vault/{id}", content).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"UpdateVaultEntryAsync failed for id={id}: {response.StatusCode}");
                    return null;
                }

                var respJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<VaultEntry>(respJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"UpdateVaultEntryAsync exception for id={id}: {ex}");
                return null;
            }
        }

        public async Task<bool> DeleteVaultEntryAsync(long id, long userId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/vault/{id}?userId={userId}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"DeleteVaultEntryAsync failed for id={id}, userId={userId}: {response.StatusCode}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"DeleteVaultEntryAsync exception for id={id}, userId={userId}: {ex}");
                return false;
            }
        }

        public async Task<List<VaultEntry>> GetVaultEntriesByUserIdAsync(long userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/vault/user/{userId}").ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"GetVaultEntriesByUserIdAsync failed for userId={userId}: {response.StatusCode}");
                    return new List<VaultEntry>();
                }

                var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<List<VaultEntry>>(json, _jsonOptions) ?? new List<VaultEntry>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"GetVaultEntriesByUserIdAsync exception for userId={userId}: {ex}");
                return new List<VaultEntry>();
            }
        }
        public async Task<DecryptResponse?> DecryptVaultPasswordAsync(long vaultEntryId, string masterKeyBase64, string password)
        {
            var url = $"api/vault/{vaultEntryId}/decrypt";

            var decryptRequest = new DecryptRequest
            {
                MasterKeyBase64 = masterKeyBase64,
                Password = password
            };

            var json = JsonSerializer.Serialize(decryptRequest, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            Debug.WriteLine($"[DecryptVaultPasswordAsync] Response content: {responseContent}");

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<DecryptResponse>(responseContent, _jsonOptions);
                return result;
            }

            Console.Error.WriteLine($"[DecryptVaultPasswordAsync] Failed with status: {response.StatusCode}");
            return null;
        }

    }
}