using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace NotificationReceiver.Models
{
    [DataContract]
    public class ResponseDto
    {
        [DataMember]
        public string ResponseCode { get; set; }
    }
}