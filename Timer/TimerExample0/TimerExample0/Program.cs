using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimerExample0
{
    class Program
    {
        static void Main(string[] args)
        {
            TimerExample.Start();
            // Part 3: call PrintTimes every 3 seconds.
            while (true)
            {
                // Print results.
                TimerExample.PrintTimes();
                // Wait 2 seconds.
                Console.WriteLine("WAITING");
                System.Threading.Thread.Sleep(2000);
            }
        }
    }
}
