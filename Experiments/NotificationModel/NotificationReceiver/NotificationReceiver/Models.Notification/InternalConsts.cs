using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models.Notification
{
    public class InternalConsts
    {
        public const string InvalidRequest = "Request cannot be null!";
        public const string InvalidProgramCode = "Invalid program code!";
        public const string InvalidVoucherNumber = "Invalid voucher number!";
        public const string InvalidVoucherStatus = "Invalid voucher status!";
        public const string InvalidActionDate = "Invalid action date!";
        public const string InvalidVoucherGuid = "Invalid VoucherGuid!";
        public const string InvalidUrl = "Invalid action url!";
        public const string InvalidClientCode = "Invalid client code!";
        public const string LINEB2B_Invalid_ChannelId = "LINEB2B invalid channel Id!";
        public const string LINEB2B_Invalid_ChannelSecret = "LINEB2B invalid channel Secret!";
        public const string LINEB2B_Voucher_Status_Redemption = "001";
        public const string LINEB2B_Voucher_Status_CancelRedemption = "002";
        public const string LINEB2B_Voucher_No_PlaceHolder = "{couponNo}";
    }
}