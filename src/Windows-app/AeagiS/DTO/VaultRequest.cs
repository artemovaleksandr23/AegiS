using AeagiS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    public class VaultRequest
    {
        [JsonPropertyName("entry")]
        public VaultEntry Entry { get; set; }

        [JsonPropertyName("masterKeyBase64")]
        public string MasterKeyBase64 { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
