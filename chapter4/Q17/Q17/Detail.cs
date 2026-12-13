using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q17
{
    public class Detail
    {
        string _name;
        string _pwd;
        string _msg;

        internal string Name
        {
            get { return _name + "friend"; }
            set { _name = value; }
        }
        internal string Pwd
        {
            get { return "Your password is: " + _pwd; }
            set { _pwd = value; }
        }
        internal string Msg
        {
            get { return "Your message is: " + _msg; }
            set { _msg = value; }
        }
    }
}
