using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer
{
    public interface IMessageDistributor
    {
        void Start();
        void Stop();
        void ReloadMessage();
        bool GetWork(out IExecutable work);
        void TestLoadMessage();
    }
}
