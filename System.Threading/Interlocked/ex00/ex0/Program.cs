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
        /*
         https://www.c-sharpcorner.com/UploadFile/1d42da/interlocked-class-in-C-Sharp-threading/
             */
        static void ThreadMethod()
        {
            for (int i = 0; i < 10; i++)
            {
                new CountClass();
            }
        }

        class CountClass
        {
            static int unsafeInstanceCount = 0;
            static int safeInstanceCount = 0;
            static public int UnsafeInstanceCount
            {
                get { return unsafeInstanceCount; }
            }
            static public int SafeInstanceCount
            {
                get { return safeInstanceCount; }
            }
            public CountClass()
            {
                unsafeInstanceCount++;
                Interlocked.Increment(ref safeInstanceCount);
            }

            ~CountClass()
            {
                unsafeInstanceCount--;
                Interlocked.Decrement(ref safeInstanceCount);
            }
        }


        static void Main(string[] args)
        {
            Thread thread1 = new Thread(new ThreadStart(ThreadMethod));
            Thread thread2 = new Thread(new ThreadStart(ThreadMethod));
            thread1.Start();
            thread2.Start();
            thread1.Join();
            thread2.Join();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine(CountClass.UnsafeInstanceCount);
            Console.WriteLine(CountClass.SafeInstanceCount);
            Console.Read();
        }
    }
}
