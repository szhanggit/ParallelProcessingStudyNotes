using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ex0
{
    /*
     https://dotnettutorials.net/lesson/semaphore-in-multithreading/

        For example, 
        if we set the maximum count value as 3 and initial count value 0, 
        it means 3 threads are already in the critical section. 
        If we set the maximum count value as 3 and the initial count value 2. 
        It means a maximum of 3 threads can enter into the critical section and there is one thread 
        that is currently in the critical section. 
         */
    class Program
    {
        public static Semaphore semaphore = new Semaphore(1, 1);
        static void Main(string[] args)
        {
            for (int i = 1; i <= 10; i++)
            {
                Thread threadObject = new Thread(DoSomeTask)
                {
                    Name = "Thread " + i
                };
                threadObject.Start(i);
            }
            Console.ReadKey();
        }

        static void DoSomeTask(object id)
        {
            Console.WriteLine(Thread.CurrentThread.Name + " Wants to Enter into Critical Section for processing");
            try
            {
                //Blocks the current thread until the current WaitHandle receives a signal.   
                semaphore.WaitOne();
                Console.WriteLine("Success: " + Thread.CurrentThread.Name + " is Doing its work");
                Thread.Sleep(5000);
                Console.WriteLine(Thread.CurrentThread.Name + "Exit.");
            }
            finally
            {
                //Release() method to releage semaphore  
                semaphore.Release();
            }
        }
    }
}
