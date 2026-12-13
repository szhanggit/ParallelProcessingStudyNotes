using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace VeryBasicThread0
{
    /*
     https://dotnettutorials.net/lesson/constructors-of-thread-class-csharp/
         */
    class Program
    {
        static void Main(string[] args)
        {
            /*
             It’s a two steps process. 
             First, we need to create the ThreadStart delegate instance 
             and while creating the instance to its constructor we need to pass the method name 
             which we want to execute. 
             In the second step to the Constructor of Thread class, 
             we need to pass the ThreadStart instance as a parameter.
             */
            ThreadStart ts = new ThreadStart(DisplayNumbers);
            Thread t1 = new Thread(ts);
            //Thread t1 = new Thread(DisplayNumbers);
            t1.Start();
            Console.Read();
        }

        static void DisplayNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Method1 :" + i);
            }
        }
    }
}
