using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Backgroundex
{
    class Program
    {
        /*
         A thread which leaves its process when the Main method leaves its process, 
         these types of the thread are known as the background threads. 
         Or in other words, 
         the life of the background thread depends upon the life of the main thread. 
         If the main thread finishes its process, 
         then background thread also ends its process.

Note: If you want to use a background thread in your program, 
then set the value of IsBackground property of the thread to true.
             */
        static void Main(string[] args)
        {
            // Creating and initializing thread 
            Thread thr = new Thread(mythread);

            // Name of the thread is Mythread 
            thr.Name = "Mythread";
            thr.Start();

            // IsBackground is the property of Thread 
            // which allows thread to run in the background 
            thr.IsBackground = true;

            Console.WriteLine("Main Thread Ends!!");
        }

        // Static method 
        static void mythread()
        {

            // Display the name of the  
            // current working thread 
            Console.WriteLine("In progress thread is: {0}",
                                Thread.CurrentThread.Name);

            Thread.Sleep(2000);

            Console.WriteLine("Completed thread is: {0}",
                              Thread.CurrentThread.Name);
        }
    }
}
