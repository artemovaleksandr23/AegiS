using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    public static class SessionManager
    {
        public static long CurrentUserId { get; set; }
        public static string MasterKeyBase64 { get; set; }

        public static bool IsAuthenticated => CurrentUserId > 0;
    }

}
