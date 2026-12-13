using RequestConsumer.Lib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer
{
    public abstract class Work : IExecutable
    {
        protected eMessage message;
        protected Action<eMessage> WorkFinished;

        public Work(eMessage message)
        {
            this.message = message;
        }

        public Work(eMessage message, Action<eMessage> workFinishedCallback)
            : this(message)
        {
            WorkFinished = workFinishedCallback;
        }

        public abstract bool Execute();

        protected void LogTimeCost(Stopwatch sw, string infoFormat)
        {
            sw.Restart();
        }
    }
}
