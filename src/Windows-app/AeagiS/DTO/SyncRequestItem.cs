using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AeagiS.Models;

namespace AeagiS.DTO
{
    public class SyncRequestItem
    {
        public enum OperationTypeEnum
        {
            INSERT,
            UPDATE,
            DELETE
        }

        public OperationTypeEnum OperationType { get; set; }
        public VaultEntry VaultEntry { get; set; }
        public string SyncStatus { get; set; }
    }
}
