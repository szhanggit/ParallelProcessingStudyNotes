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
        static int _value;

        static void Main(string[] args)
        {
            Thread thread1 = new Thread(new ThreadStart(A));
            Thread thread2 = new Thread(new ThreadStart(A));
            thread1.Start();
            thread2.Start();
            //thread1.Join();
            //thread2.Join();

            Thread.Sleep(2000);
            Console.WriteLine(Program._value);
            Console.ReadKey();
        }

        static void A()
        {
            // Add one.
            Interlocked.Add(ref Program._value, 1);
        }
    }
}
