using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models.Notification
{
    public class CommonConsts
    {
        #region Extension Data Field

        public const string Address = "Address";
        public const string SecurityKey = "SecurityKey";
        public const string LINEB2B_ChannelId = "X-LINE-ChannelId";
        public const string LINEB2B_ChannelSecret = "X-LINE-ChannelSecret";
        #endregion

        public static readonly string NotificationReceiverSimulator = "NotificationReceiverSimulator";
    }
}