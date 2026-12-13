using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ex2
{
    class Program
    {
        static long _value1;

        static void Main(string[] args)
        {
            Thread thread1 = new Thread(new ThreadStart(A));
            thread1.Start();
            thread1.Join();

            // Written [2]
            Console.WriteLine("1: " + Interlocked.Read(ref Program._value1));
            Console.ReadKey();
        }

        static void A()
        {
            // Replace value with 10.
            Interlocked.Exchange(ref Program._value1, 10);

            // CompareExchange: if 10, change to 20.
            long result = Interlocked.CompareExchange(ref Program._value1, 20, 10);

            // Returns original value from CompareExchange [1]
            Console.WriteLine("2: " + result);
        }
    }
}
