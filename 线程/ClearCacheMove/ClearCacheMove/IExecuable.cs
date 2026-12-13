using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearCacheMove
{
    internal interface IExecuable
    {
        string Name { get; set; }
        int Execute();
        Task Task { set; }
    }
}
