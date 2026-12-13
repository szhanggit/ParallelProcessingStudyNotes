using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models.Notification
{
    public class CarrefourCbonRequestDto : BasicRequestDto
    {
        public string MerchantCode { get; set; }
        public string MerchantName { get; set; }
        public string ShopCode { get; set; }
        public string ShopName { get; set; }
    }
}