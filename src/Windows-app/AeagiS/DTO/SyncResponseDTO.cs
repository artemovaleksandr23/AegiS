using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AeagiS.DTO
{
    public class SyncResponseDTO
    {
        public List<SyncChangeDTO> Changes { get; set; }
        public DateTime LastSyncTime { get; set; }
    }
}
