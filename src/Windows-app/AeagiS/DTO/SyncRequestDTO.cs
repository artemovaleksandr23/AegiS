using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    using System.Text.Json.Serialization;

    public enum OperationType
    {
        [JsonPropertyName("INSERT")]
        INSERT,
        [JsonPropertyName("UPDATE")]
        UPDATE,
        [JsonPropertyName("DELETE")]
        DELETE
    }

    public enum SyncStatus
    {
        [JsonPropertyName("PENDING")]
        PENDING,
        [JsonPropertyName("DONE")]
        DONE,
        [JsonPropertyName("FAILED")]
        FAILED
    }

    public class SyncQueueRequest
    {
        public long UserId { get; set; }
        public long VaultEntryId { get; set; }
        public OperationType OperationType { get; set; }
        public SyncStatus SyncStatus { get; set; } = SyncStatus.PENDING;
    }
}


