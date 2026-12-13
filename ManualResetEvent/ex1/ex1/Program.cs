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
        static ManualResetEvent manualResetEvent = new ManualResetEvent(true);
        /*
          When the boolean variable is false then it blocks all threads and 
          when the boolean variable is true it unblocks all threads.
             */

        static void Main(string[] args)
        {
            Task task = Task.Factory.StartNew(() =>
            {
                GetDataFromServer(1);
            });

            Task.Factory.StartNew(() =>
            {
                GetDataFromServer(2);
            });


            //Send first signal to get first set of data from server 1 and server 2
            manualResetEvent.Set();
            manualResetEvent.Reset();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            //Send second signal to get second set of data from server 1 and server 2
            manualResetEvent.Set();

            Console.ReadLine();

            /* Result
                * I get first data from server1
                * I get first data from server2
                * I get second data from server1
                * I get second data from server2
                * All the data collected from server2
                * All the data collected from server1
                */
        }

        static void GetDataFromServer(int serverNumber)
        {
            //Calling any webservice to get data
            Console.WriteLine("I get first data from server" + serverNumber);
            manualResetEvent.WaitOne();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("I get second data from server" + serverNumber);
            manualResetEvent.WaitOne();
            Console.WriteLine("All the data collected from server" + serverNumber);
        }
    }
}
