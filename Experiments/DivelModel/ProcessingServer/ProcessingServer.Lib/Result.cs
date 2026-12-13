using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcessingServer.Lib
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public string SPId { get; set; }
        public string SPStatus { get; set; }
        public string ExtensionInfo { get; set; }
    }
}
