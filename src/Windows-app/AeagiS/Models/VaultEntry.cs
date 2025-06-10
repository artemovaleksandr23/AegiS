using AeagiS.Models;
using System.Text.Json.Serialization;

namespace AeagiS.Models
{
    public class VaultEntry
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("userId")]
        public long UserId { get; set; }

        [JsonPropertyName("user")]
        public User User { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("passwordEncrypted")]
        public string PasswordEncrypted { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("lastUsed")]
        public DateTime? LastUsed { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore]
        public string PasswordDecrypted { get; set; }

        [JsonPropertyName("plainPassword")]
        public string PasswordPlain { get; set; }
    }

}