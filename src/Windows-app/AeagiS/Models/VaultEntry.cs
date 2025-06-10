using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS
{
    public class VaultEntry
    {
        public long Id { get; set; }
        public long UserId { get; set; }  // для связи с User
        public string Title { get; set; }
        public string Username { get; set; }
        public string PasswordEncryptedBase64 { get; set; }  // base64-кодированный пароль
        public string Url { get; set; }
        public string Notes { get; set; }
        public DateTime? LastUsed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
