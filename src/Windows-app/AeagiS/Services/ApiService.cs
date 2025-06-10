using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AeagiS.Models;
using AeagiS.DTO;
using AeagiS.DTO;
using AeagiS.Models;
using AeagiS;

namespace AeagiS.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(string baseUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // ======================
        // UserController методы
        // ======================

        public async Task<List<User>> GetAllUsersAsync()
        {
            var response = await _httpClient.GetAsync("/api/users");
            if (!response.IsSuccessStatusCode) return new List<User>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<User>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<User>();
        }

        public async Task<User?> GetUserByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"/api/users/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<User>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<User?> RegisterUserAsync(User user)
        {
            var json = JsonSerializer.Serialize(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/users/register", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<User>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<User?> UpdateUserAsync(long id, User updatedUser)
        {
            updatedUser.Id = id;
            var json = JsonSerializer.Serialize(updatedUser);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/users/{id}", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<User>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> DeleteUserAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"/api/users/{id}");
            return response.IsSuccessStatusCode;
        }


        // ======================
        // SyncQueueController методы
        // ======================

        public async Task<SyncQueue?> CreateSyncQueueAsync(SyncQueue syncQueue)
        {
            var json = JsonSerializer.Serialize(syncQueue);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/sync-queue", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SyncQueue>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<SyncQueue?> GetSyncQueueByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"/api/sync-queue/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SyncQueue>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<SyncQueue?> UpdateSyncQueueAsync(long id, SyncQueue updatedSyncQueue)
        {
            updatedSyncQueue.Id = id;
            var json = JsonSerializer.Serialize(updatedSyncQueue);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/sync-queue/{id}", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SyncQueue>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> DeleteSyncQueueAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"/api/sync-queue/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<SyncQueue>> GetSyncQueueByUserIdAsync(long userId)
        {
            var response = await _httpClient.GetAsync($"/api/sync-queue/user/{userId}");
            if (!response.IsSuccessStatusCode) return new List<SyncQueue>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<SyncQueue>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<SyncQueue>();
        }


        // ======================
        // SyncController методы
        // ======================

        public async Task SyncAsync(string base64MasterKey, List<SyncRequestItem> requestItems)
        {
            var json = JsonSerializer.Serialize(requestItems);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            _httpClient.DefaultRequestHeaders.Remove("X-Master-Key");
            _httpClient.DefaultRequestHeaders.Add("X-Master-Key", base64MasterKey);

            var response = await _httpClient.PostAsync("/api/sync", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Sync failed: {response.StatusCode} {error}");
            }
        }


        // ======================
        // DeviceController методы
        // ======================

        public async Task<Device?> CreateDeviceAsync(Device device)
        {
            var json = JsonSerializer.Serialize(device);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/devices", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Device>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<Device?> GetDeviceByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"/api/devices/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Device>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<Device?> UpdateDeviceAsync(long id, Device updatedDevice)
        {
            var json = JsonSerializer.Serialize(updatedDevice);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"/api/devices/{id}", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Device>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> DeleteDeviceAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"/api/devices/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Device>> GetDevicesByUserIdAsync(long userId)
        {
            var response = await _httpClient.GetAsync($"/api/devices/user/{userId}");
            if (!response.IsSuccessStatusCode) return new List<Device>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Device>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Device>();
        }

        public async Task<Device?> UpdateLastSyncTimeAsync(long deviceId)
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"/api/devices/{deviceId}/sync");
            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Device>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<SyncResponseDTO?> SyncDeviceAsync(long deviceId, SyncRequestDTO requestDto)
        {
            var json = JsonSerializer.Serialize(requestDto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"/api/devices/{deviceId}/sync", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SyncResponseDTO>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> UploadChangesAsync(long deviceId, List<SyncChangeDTO> clientChanges)
        {
            var json = JsonSerializer.Serialize(clientChanges);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"/api/devices/{deviceId}/uploadChanges", content);

            return response.IsSuccessStatusCode;
        }


        // ======================
        // VaultController методы
        // ======================

        public async Task<VaultEntry?> CreateVaultEntryAsync(VaultRequest vaultRequest)
        {
            var json = JsonSerializer.Serialize(vaultRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/vault", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<VaultEntry>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<VaultEntry?> UpdateVaultEntryAsync(long id, VaultRequest vaultRequest)
        {
            var json = JsonSerializer.Serialize(vaultRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/vault/{id}", content);
            if (!response.IsSuccessStatusCode) return null;

            var respJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<VaultEntry>(respJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<VaultEntry?> GetVaultEntryByIdAsync(long id)
        {
            var response = await _httpClient.GetAsync($"/api/vault/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<VaultEntry>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<List<VaultEntry>> GetVaultEntriesByUserIdAsync(long userId)
        {
            var response = await _httpClient.GetAsync($"/api/vault/user/{userId}");
            if (!response.IsSuccessStatusCode) return new List<VaultEntry>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<VaultEntry>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<VaultEntry>();
        }

        public async Task<bool> DeleteVaultEntryAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"/api/vault/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
