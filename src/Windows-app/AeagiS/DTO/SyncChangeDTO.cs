using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AeagiS.Models;

namespace AeagiS.DTO
{
    public class SyncChangeDTO
    {
        public long EntryId { get; set; }
        public string OperationType { get; set; } // "INSERT", "UPDATE", "DELETE"
        public VaultEntry VaultEntry { get; set; }
    }
}
