using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MockThirdParty.Models
{
    public class ThirdPartyItem
    {
        public int Id { get; set; }
        public string ProgramCode { get; set; }
	    public string VoucherNo { get; set; }
	    public int Status { get; set; }       
        public DateTime ActionDate { get; set; }
        public string CheckSum { get; set; }
        public string ItemType { get; set; }
    }
}