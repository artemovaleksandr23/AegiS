using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    public class DecryptResponse
    {
        public string Status { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
