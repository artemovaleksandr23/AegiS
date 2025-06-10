using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    public class VaultRequest
    {
        public VaultEntry Entry { get; set; }
        public string MasterKeyBase64 { get; set; }
        public string Password { get; set; }
    }
}
