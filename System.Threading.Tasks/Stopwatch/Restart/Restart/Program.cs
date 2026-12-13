using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

namespace Restart
{
    class Program
    {
        static void Main(string[] args)
        {
            Stopwatch stop = Stopwatch.StartNew();
            Thread.Sleep(1000);
            stop.Restart();
            Thread.Sleep(1000);
            Console.WriteLine(stop.ElapsedMilliseconds);
            Console.ReadKey();
        }
    }
}
