using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BasicThreadex1
{
    class Program
    {
        /*
         https://www.geeksforgeeks.org/how-to-create-threads-in-c-sharp/?ref=rp
             */
        static void Main(string[] args)
        {
            // Creating and initializing threads 
            Thread a = new Thread(ExThread.thread1);
            Thread b = new Thread(ExThread.thread2);
            a.Start();
            b.Start();

            Console.ReadKey();
        }
    }
}
