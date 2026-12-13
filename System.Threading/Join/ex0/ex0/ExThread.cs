using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ex0
{
    public class ExThread
    {
        // Non-Static method 
        public void mythread()
        {
            for (int x = 0; x < 4; x++)
            {
                Console.WriteLine(x);
                Thread.Sleep(100);
            }
        }

        // Non-Static method 
        public void mythread1()
        {
            Console.WriteLine("2nd thread is Working..");
        }
    }
}
