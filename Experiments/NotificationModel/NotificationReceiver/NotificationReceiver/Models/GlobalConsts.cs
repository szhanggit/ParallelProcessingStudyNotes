using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models
{
    public class GlobalConsts
    {
        public const string ProviderConfigFile = "NotificationProvider.xml";
        public const int DefaultMaxNotificationPools = 4;
        public const string DefaultMaxRunningTime = "00:01:00";
        public const int DefaultMaxTryCount = 3;

        #region Client Codes

        public const string CC_LINE = "LINE";
        public const string CC_HERE2SHOP = "Here2Shop";
        public const string CC_YAHOO = "Yahoo";
        public const string CC_LINEB2B = "LINEB2B";
        public const string CC_CathayLife = "CathayLife";
        public const string CC_Momo = "Momo";
        public const string CC_CarrefourCbon = "CarrefourCbon";
        public const string CC_TaiwanMobile = "TaiwanMobile";
        public const string CC_MPCYAHOO = "MPCYahoo";
        public const string CC_ESunBank = "ESunBank";
        public const string CC_TWServices = "TWServices";
        public const string CC_ESunBankPlatform = "ESunBankPlatform";
        public const string CC_ESunBankProject = "ESunBankProject";
        public const string CC_YuantaBank = "YuantaBank";
        public const string CC_OpenLife = "OpenLife";
        public const string CC_MWV = "MWV";
        public const string CC_Common = "Common";
        public const string CC_CitibDayEvent = "CitibDayEvent";
        public const string CC_OCBCGiftPack = "OCBCGiftPack";
        public const string CC_ByStatus = "ByStatus";
        public const string CC_ByTransaction = "ByTransaction";
        #endregion

        #region Exceptions

        public const string EX_ProviderNotFound = "Notification provider not found! Please check if the provider has been configured.";
        public const string EX_NotifyTimeout = "Notification is running out of time! Please check the 'MaxRunningTime' configuration or make sure the provider service is running correctly.";

        #endregion
    }
}