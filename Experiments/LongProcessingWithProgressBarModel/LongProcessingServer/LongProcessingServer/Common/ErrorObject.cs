using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LongProcessingServer.Common
{
    public class ErrorObject
    {
        public byte Severity { get; set; }
        public string ErrorMessage { get; set; }
        public string DetailMessage { get; set; }
        public List<ErrorMessage> Messages { get; private set; }

        public ErrorObject()
        {
            Messages = new List<ErrorMessage>();
        }
    }
}