using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS
{
    public class SyncQueue
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string OperationType { get; set; } // INSERT, UPDATE, DELETE
        public string EntityType { get; set; } // Например, "VaultEntry"
        public long EntityId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
