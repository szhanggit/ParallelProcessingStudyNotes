using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Linq;
using System.Threading;

namespace NotificationReceiver.Models
{
    public class NotificationPoolService
    {
        private static readonly Lazy<NotificationPoolService> instance = new Lazy<NotificationPoolService>(() => new NotificationPoolService(), LazyThreadSafetyMode.ExecutionAndPublication);
        private ConcurrentBag<NotificationHandler> pools;
        private int maxPools;
        private NotificationPoolService()
        {
            if (!int.TryParse("3", out maxPools))
            {
                maxPools = 4;
            }

            pools = new ConcurrentBag<NotificationHandler>();
        }

        public static NotificationPoolService Instance
        {
            get
            {
                return instance.Value;
            }
        }

        public NotificationHandler GetOne()
        {
            //Find if there is any free pool existing.
            var pool = pools.FirstOrDefault(p => p.Depth == 0);
            if (pool == null)
            {
                //The pools is not initialzed or full.
                if (pools.Count <= 0 || pools.Count < maxPools)
                {
                    pool = new NotificationHandler();
                    pools.Add(pool);
                }
                else
                {
                    pool = pools.OrderBy(p => p.Depth).First();
                }
            }

            return pool;
        }
    }
}