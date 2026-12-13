using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LongProcessingServer.Common
{
    public enum ExecuteStatus
    {
        Processing,
        Finished,
        Fail,
        NotStart,
        NotMatch
    }
}