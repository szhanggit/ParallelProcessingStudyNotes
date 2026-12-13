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
        static void Main(string[] args)
        {
            CountdownEvent countObject = new CountdownEvent(10);
            int[] result = new int[10];


            for (int i = 0; i < 10; ++i)
            {
                int j = i;
                Task.Factory.StartNew(() =>
                {

                    Thread.Sleep(TimeSpan.FromSeconds(3));
                    result[j] = j * 10;

                    countObject.Signal();
                });
            }

            countObject.Wait();

            foreach (var r in result)
            {
                Console.WriteLine(r);
            }

            Console.ReadLine();
        }
    }
}
