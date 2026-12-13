using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BasicThreadex0
{
    class Program
    {
        /*
         https://www.geeksforgeeks.org/how-to-create-threads-in-c-sharp/?ref=rp
             */
        static void Main(string[] args)
        {
            // Creating object of ExThread class 
            ExThread obj = new ExThread();

            // Creating thread 
            // Using thread class 
            //Thread thr = new Thread(new ThreadStart(obj.mythread1));
            Thread thr = new Thread(obj.mythread1);
            thr.Start();

            Console.ReadKey();
        }
    }
}
