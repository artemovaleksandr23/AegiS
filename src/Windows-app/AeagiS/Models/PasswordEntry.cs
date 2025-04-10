using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.Models
{
    class PasswordEntry
    {
        public string ServiceName { get; set; }
        public string EncryptedPassword { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
