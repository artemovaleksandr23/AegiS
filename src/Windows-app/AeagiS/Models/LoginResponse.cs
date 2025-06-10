using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.Models
{
    public class LoginResponse
    {
        public string Message { get; set; }
        public string UserId { get; set; }
        public string MasterKeyBase64 { get; set; }
    }
}
