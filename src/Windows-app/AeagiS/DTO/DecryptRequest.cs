using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    public class DecryptRequest
    {
        public string MasterKeyBase64 { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
