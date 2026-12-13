using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace StartStopTimer
{
    public class Process
    {
        private Timer timer;
        private int period;

        public Process()
        {
            period = 1000;
            timer = new Timer(LoadMessage, null, Timeout.Infinite, period);
        }

        private void LoadMessage(object state)
        {
            Console.WriteLine($"{DateTime.Now.ToLongTimeString()}");
        }

        public void Start()
        {
            timer.Change(0, period);
        }

        public void Stop()
        {
            timer.Change(Timeout.Infinite, period);
        }
    }
}
