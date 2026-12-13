using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Foregroundex
{
    class Program
    {
        /*
         Foreground Thread

A thread which keeps on running to complete its work even if the Main thread leaves its process, 
this type of thread is known as foreground thread. 
Foreground thread does not care whether the main thread is alive or not, 
it completes only when it finishes its assigned work. Or in other words, 
the life of the foreground thread does not depend upon the main thread.
             */
        static void Main(string[] args)
        {
            // Creating and initializing thread 
            Thread thr = new Thread(mythread);
            thr.Start();
            Console.WriteLine("Main Thread Ends!!");
        }

        // Static method 
        static void mythread()
        {
            for (int c = 0; c <= 3; c++)
            {

                Console.WriteLine("mythread is in progress!!");
                Thread.Sleep(1000);
            }
            Console.WriteLine("mythread ends!!");
        }
    }
}
