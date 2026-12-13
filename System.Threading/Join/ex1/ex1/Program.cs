using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex1
{
    class Program
    {
        // Creating TimeSpan for thread 
        static TimeSpan mytime = new TimeSpan(0, 0, 1);

        static void Main(string[] args)
        {
            // Creating and initializing new thread 
            Thread thr = new Thread(mywork);
            thr.Start();

            if (thr.Join(mytime + mytime))
            {
                Console.WriteLine("New thread is terminated");
            }
            else
            {
                Console.WriteLine("Join timed out");
            }

            Console.ReadKey();
        }

        static void mywork()
        {
            Thread.Sleep(mytime);
        }
    }
}
