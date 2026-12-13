using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            /*https://blog.csdn.net/q3585914/article/details/79231268*/
            Stopwatch swTask = new Stopwatch();
            swTask.Start();

            Task t1 = Task.Factory.StartNew(() =>
            {
                AddMessage();
            });
            Task t2 = Task.Factory.StartNew(() =>
            {
                AddMessage();
            });
            Task t3 = Task.Factory.StartNew(() =>
            {
                AddMessage();
            });

            Task.WaitAll(t1, t2, t3);//同步执行
            swTask.Stop();
            Console.WriteLine("List<Product> 执行时间为：" + swTask.ElapsedMilliseconds);

            Console.ReadLine();
        }

        static void AddMessage()
        {
            DataProvider dp = new DataProvider();
            ConcurrentQueue<string> MessageList = new ConcurrentQueue<string>();
            Parallel.For(0, 1000000, (i) =>
            {
                MessageList.Enqueue(Guid.NewGuid().ToString());
            });

            dp.AddRequestMessage(MessageList);
        }
    }
}
