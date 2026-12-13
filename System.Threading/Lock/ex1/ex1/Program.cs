using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ex1
{
    class Program
    {
        static void Main(string[] args)
        {

            Thread t1 = new Thread(DisplayMessage);
            Thread t2 = new Thread(DisplayMessage);
            Thread t3 = new Thread(DisplayMessage);
            t1.Start();
            t2.Start();
            t3.Start();
            Console.Read();
        }

        private static object _lockObject = new object();
        static void DisplayMessage()
        {
            lock (_lockObject)
            {
                Console.Write("[Welcome to the ");
                Thread.Sleep(1000);
                Console.WriteLine("world of dotnet!]");
            }
        }
    }
}
