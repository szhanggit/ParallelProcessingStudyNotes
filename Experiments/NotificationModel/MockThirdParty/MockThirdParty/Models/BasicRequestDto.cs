using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MockThirdParty.Models
{
    public abstract class BasicRequestDto
    {
        public virtual string ProgramCode { get; set; }
        public virtual string VoucherNo { get; set; }
        public virtual byte Status { get; set; }
        public virtual string ActionDate { get; set; }
        public virtual string CheckSum { get; set; }
    }
}