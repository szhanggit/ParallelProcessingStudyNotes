using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models
{
    public enum NotificationStatus
    {
        Initialized = 1,
        Success = 2,
        Failed = 3
    }

    [Serializable]
    public class NotificationItem
    {
        public long Id
        {
            get;
            set;
        }

        public byte Status
        {
            get;
            set;
        }

        public string ProviderType
        {
            get;
            set;
        }

        public string ProviderCode
        {
            get;
            set;
        }

        public string Parameters
        {
            get;
            set;
        }

        public System.DateTime CreatedOn
        {
            get;
            set;
        }

        public Nullable<System.DateTime> NotifiedOn
        {
            get;
            set;
        }

        public string Response
        {
            get;
            set;
        }

        public int TryCount
        {
            get;
            set;
        }

        public string SyncToken
        {
            get;
            set;
        }
    }
}