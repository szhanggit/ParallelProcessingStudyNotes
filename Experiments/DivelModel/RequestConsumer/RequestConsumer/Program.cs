using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer
{
    class Program
    {
        static void Main(string[] args)
        {
            MessageDistributor.Default.Start();
            Console.WriteLine("System has been started.");

            string line = Console.ReadLine();
            if (line.Equals("stop"))
            {
                MessageDistributor.Default.Stop();
                Console.WriteLine("System has been stopped.");
                Console.ReadKey();
            }
        }
    }
}
