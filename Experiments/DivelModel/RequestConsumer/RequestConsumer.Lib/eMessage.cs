using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer.Lib
{
    public class eMessage
    {
        public long Id;
        public string Message;
        public string ProcessingMsgId;
        public int MessageStatus;
        public DateTime? CreatedDate;
        public DateTime? ProceccedDate;
    }
}
