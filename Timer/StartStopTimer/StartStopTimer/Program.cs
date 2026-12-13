using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StartStopTimer
{
    class Program
    {
        static void Main(string[] args)
        {
            Process p = new Process();
            p.Start();
            Console.WriteLine("Please enter something:");
            string line = Console.ReadLine();
            if (line == "as")
            {
                p.Stop();
            }
            Console.WriteLine(line);
            Console.ReadKey();
        }
    }
}
