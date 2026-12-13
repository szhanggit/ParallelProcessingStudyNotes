using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LongProcessingServer.Models
{
    public class ResponseDto
    {
        public string ResponseCode { get; set; }
        public string ProcessGuid { get; set; }
        public string type { get; set; }
        public string progress { get; set; }
        public string error { get; set; }
        public string status { get; set; }
    }
}