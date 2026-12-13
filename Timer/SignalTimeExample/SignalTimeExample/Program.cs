using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace SignalTimeExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Timer timer = new Timer(200);
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
            while (true)
            {
                // Infinite loop.
            }
        }

        private static void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // Use SignalTime.
            DateTime time = e.SignalTime;
            Console.WriteLine("TIME: " + time);
        }
    }
}
