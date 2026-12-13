using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerJob.Models
{
    public interface IScheduleService
    {
        void ExcuteScheduleJobAPI(string batchName);
    }
}
