using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LongProcessingServer.Common
{
    public interface IExecutable
    {
        string Name { get; set; }
        ExecuteStatus Status { get; set; }
        float Percentage { get; set; }
        void Execute();
    }
}
