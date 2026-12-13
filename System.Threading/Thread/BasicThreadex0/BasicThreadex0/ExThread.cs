using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicThreadex0
{
    public class ExThread
    {
        // Non-static method 
        public void mythread1()
        {
            for (int z = 0; z < 3; z++)
            {
                Console.WriteLine("First Thread");
            }
        }
    }
}
