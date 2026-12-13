using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LongProcessingServer.Common
{
    public class ErrorMessage
    {
        public string Source { get; set; }
        public string Message { get; set; }
        public object[] SourceParameters { get; set; }
        public bool NotTranslateSource { get; set; }
    }
}