using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;

namespace ServerJob.Models
{
    public class ScheduleService : IScheduleService
    {
        public void ExcuteScheduleJobAPI(string batchName)
        {
            for (int i = 0; i < 100; i++)
            {
                Thread.Sleep(1000);
            }
        }
    }
}