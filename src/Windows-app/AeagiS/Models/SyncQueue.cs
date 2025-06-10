using System;

namespace AeagiS.Models
{
    public class SyncQueue
    {
        public long Id { get; set; }

        public User User { get; set; } // Полный объект User

        public VaultEntry VaultEntry { get; set; } // Полный VaultEntry

        public string OperationType { get; set; } // INSERT, UPDATE, DELETE

        public string SyncStatus { get; set; } // PENDING, DONE и т.д.

        public DateTime? LastAttempt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
