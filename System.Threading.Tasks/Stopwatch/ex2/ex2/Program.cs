using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace ex2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a new Stopwatch.
            var stopwatch = Stopwatch.StartNew();

            // Capture the elapsed ticks and write them to the console.
            long ticks1 = stopwatch.ElapsedTicks;
            Console.WriteLine(ticks1);

            // Capture the ticks again.
            // ... This will be a larger value.
            long ticks2 = stopwatch.ElapsedTicks;
            Console.WriteLine(ticks2);
            Console.ReadKey();
        }
    }
}
