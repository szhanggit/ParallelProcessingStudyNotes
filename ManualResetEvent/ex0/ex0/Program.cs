using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ex0
{
    class Program
    {
        static void Main(string[] args)
        {
            MyThread myt = new MyThread();

            while (true)
            {
                Console.WriteLine(@"Please input either 'stop' or 'start': ");
                string str = Console.ReadLine();

                if (str.ToLower().Trim() == "stop")
                {
                    myt.Stop();
                }

                if (str.ToLower().Trim() == "start")
                {
                    myt.Start();
                }
            }
        }
    }
}
