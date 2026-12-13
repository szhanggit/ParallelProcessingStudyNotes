using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TaskRunEx
{
    class TaskRunEx
    {
        static void Main(string[] args)
        {
            Task.Run(() => {
                try { Process(); } catch (Exception ex) { throw ex; }
            });
            Console.WriteLine("All Finished!");
            Console.ReadKey();
        }

        static void Process()
        {
            for (int i = 0; i < 10000; i++)
            {
                Thread.Sleep(500);
                Console.WriteLine(i.ToString());
            }
        }
    }
}
