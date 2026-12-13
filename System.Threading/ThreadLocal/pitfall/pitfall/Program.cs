using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace pitfall
{
    class Program
    {
        private static void ThreadFun()
        {
            Console.WriteLine("Thread {0} starting.....", Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine("TData for this thread is \"{0}\"", TLSFlied.Tdata);
            Console.WriteLine("thread {0} exiting", Thread.CurrentThread.ManagedThreadId);
        }
        static void Main(string[] args)
        {
            Thread t1 = new Thread(new ThreadStart(ThreadFun));
            Thread t2 = new Thread(new ThreadStart(ThreadFun));
            t1.Start();
            t2.Start();
            Console.Read();
        }
    }
}
