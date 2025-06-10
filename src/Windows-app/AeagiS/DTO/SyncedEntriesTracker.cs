using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.DTO
{
    public static class SyncedEntriesTracker
    {
        private static readonly HashSet<long> syncedIds = new HashSet<long>();

        public static bool IsSynced(long id) => syncedIds.Contains(id);

        public static void MarkAsSynced(long id) => syncedIds.Add(id);
    }
}
