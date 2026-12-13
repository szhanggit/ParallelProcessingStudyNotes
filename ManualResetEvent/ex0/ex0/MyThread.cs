using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex0
{
    class MyThread
    {
        Thread t = null;
        ManualResetEvent manualEvent = new ManualResetEvent(true);//为trur,一开始就可以执行

        private void Run()
        {
            while (true)
            {
                this.manualEvent.WaitOne();//like a receiver
                Console.WriteLine("Here is: {0}", Thread.CurrentThread.ManagedThreadId);
                Thread.Sleep(5000);
            }
        }

        public void Start()
        {
            this.manualEvent.Set();
        }

        public void Stop()
        {
            this.manualEvent.Reset();
        }

        public MyThread()
        {
            t = new Thread(this.Run);
            t.Start();
        }

    }
}
