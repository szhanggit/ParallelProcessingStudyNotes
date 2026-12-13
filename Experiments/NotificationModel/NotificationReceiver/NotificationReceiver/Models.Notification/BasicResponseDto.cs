using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models.Notification
{
    public abstract class BasicResponseDto
    {
        public virtual string returnCode { get; set; }
        public virtual string returnMessage { get; set; }
    }
}