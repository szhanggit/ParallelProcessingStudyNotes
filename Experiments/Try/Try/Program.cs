using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Try
{
    class Program
    {
        // Creating a semaphore with initial count 2 and maximum count 3
        static Semaphore semaphore = new Semaphore(2, 3);
        static void Main(string[] args)
        {
            // Creating and starting 5 threads
            for (int i = 0; i < 5; i++)
            {
                Thread thread = new Thread(WorkerThread);
                thread.Start(i);
            }

            Console.ReadLine();
        }

        static void WorkerThread(object number)
        {
            Console.WriteLine("Thread " + number + " is waiting to enter.");
            semaphore.WaitOne(); // Acquire a semaphore
            Console.WriteLine("Thread " + number + " has entered.");

            // Simulating some work being done
            Thread.Sleep(2000);

            Console.WriteLine("Thread " + number + " is leaving.");
            semaphore.Release(); // Release the semaphore
        }
    }
}
