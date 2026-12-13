using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace UsingStatementExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Use Timer in a using-statement.
            // ... This ensures it is disposed correctly.
            using (Timer timer = new Timer())
            {
                timer.Interval = 1000;
                timer.Elapsed += Timer_Elapsed;
                timer.Start();
                System.Threading.Thread.Sleep(10000);
            }
        }

        private static void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Console.WriteLine("ONE SECOND PASSED");
        }
    }
}
