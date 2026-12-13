using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;

namespace ex3
{
    class Program
    {
        static object _locker = new object();
        static int _test;
        const int _max = 10000000;
        static void Main(string[] args)
        {
            var s1 = Stopwatch.StartNew();
            for (int i = 0; i < _max; i++)
            {
                lock (_locker)
                {
                    _test++;
                }
            }
            s1.Stop();
            var s2 = Stopwatch.StartNew();
            for (int i = 0; i < _max; i++)
            {
                Interlocked.Increment(ref _test);
            }
            s2.Stop();
            Console.WriteLine(_test);
            Console.WriteLine(((double)(s1.Elapsed.TotalMilliseconds * 1000000) /
                _max).ToString("0.00 ns"));
            Console.WriteLine(((double)(s2.Elapsed.TotalMilliseconds * 1000000) /
                _max).ToString("0.00 ns"));
            Console.Read();
        }

    }
}
