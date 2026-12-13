using System;
using System.Threading;
using System.Threading.Tasks;
//https://blog.csdn.net/codingriver/article/details/83342267
namespace ex0
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Main thread ManagedThreadId:" + Thread.CurrentThread.ManagedThreadId);
            AsyncTest();
        }

        static async void AsyncTest()
        {
            Console.WriteLine("*******Start************ManagedThreadId:" + Thread.CurrentThread.ManagedThreadId);
            Task<int> taskA = Print();
            Console.WriteLine("*********Middle**********ManagedThreadId:" + Thread.CurrentThread.ManagedThreadId);
            //int a = taskA.Result;
            int a = await taskA;
            Console.WriteLine("*********End**********ManagedThreadId:" + Thread.CurrentThread.ManagedThreadId);
            Console.WriteLine($"a is {a}");
        }

        static Task<int> Print()
        {
            var tcs = new TaskCompletionSource<int>();
            var thrd = new Thread(() =>
            {
                Console.WriteLine("Child thread ManagedThreadId:" + Thread.CurrentThread.ManagedThreadId);
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("===========Wait==========" + i);
                    System.Threading.Thread.Sleep(1000);
                }
                tcs.SetResult(99);

            });
            thrd.Start();
            return tcs.Task;
        }


    }
}

/*
 If use int a = taskA.Result, main thread will remain the same.
 If use await taskA, child thread will finish the rest of work.
     */
