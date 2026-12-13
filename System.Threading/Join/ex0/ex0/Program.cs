using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex0
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creating instance for 
            // mythread() method 
            ExThread obj = new ExThread();

            // Creating and initializing threads  
            Thread thr1 = new Thread(new ThreadStart(obj.mythread));
            Thread thr2 = new Thread(new ThreadStart(obj.mythread1));
            thr1.Start();

            // Join thread 
            thr1.Join();// By using thr1.Join(); statement, 
                        //we will send the calling of thr2 into waiting 
                        //until the work of thr1 thread is completed. 
            //After that thr2 thread executes.



            thr2.Start();

            Console.ReadKey();
        }
    }
}
