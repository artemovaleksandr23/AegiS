using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.Models
{
    public class Device
    {
        public long Id { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }   // Например, "Android", "iOS", "Desktop"
        public string DeviceIdentifier { get; set; }  // UUID или что-то уникальное
        public long UserId { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime? LastActiveAt { get; set; }
    }
}
