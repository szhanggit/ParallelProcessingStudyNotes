using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pitfall
{
    public class TLSFlied
    {
        [ThreadStatic]
        public static TLS Tdata = new TLS();
    }
}
