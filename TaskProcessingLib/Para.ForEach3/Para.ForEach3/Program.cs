using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Para.ForEach3
{
    class Program
    {
        static void Main(string[] args)
        {
            var options = new ParallelOptions()
            {
                MaxDegreeOfParallelism = -1
            };
            List<int> integerList = Enumerable.Range(0, 10).ToList();
            Parallel.ForEach(integerList, options, i =>
            {
                Console.WriteLine(@"value of i = {0}, thread = {1}",
                    i, Thread.CurrentThread.ManagedThreadId);
            });

            Console.WriteLine("Press any key to exist");
            Console.ReadLine();
        }
    }
}
