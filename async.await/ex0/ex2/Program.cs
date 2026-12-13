using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
//https://blog.csdn.net/codingriver/article/details/83342267
namespace ex2
{
    class Program
    {
        static void Main(string[] args)
        {
            Main1();
            Main2();
        }

        static void Main1()
        {
            AsyncMethod1();
            Console.WriteLine("Main finished!!!");
            //这里是为了处理Task启动一个后台线程的问题，主线程结束时，后台线程自动关闭
            Thread.Sleep(5000);
        }
        static async void AsyncMethod1()
        {
            Console.WriteLine("主线程id:" + Thread.CurrentThread.ManagedThreadId);


            //切换线程等待完成
            string res = await Task.Run<string>(() => {
                Thread.Sleep(1000);
                Console.WriteLine("func thread id:" + Thread.CurrentThread.ManagedThreadId);
                return "hello";
            });

            Console.WriteLine("AsyncMethod finished!!!");

        }

        /// <summary>
        /// 
        /// </summary>
        static void Main2()
        {
            Console.WriteLine("===============================================");
            AsyncMethod2();
            Console.WriteLine("Main2 finished!!!");
            //这里是为了处理Task启动一个后台线程的问题，主线程结束时，后台线程自动关闭
            Thread.Sleep(5000);
        }

        /// <summary>
        /// 两个task同时执行
        /// </summary>
        static async void AsyncMethod2()
        {
            Task<string> t1 = GreetingAsync("Wang", 500);
            Task<string> t2 = GreetingAsync("Codingriver");
            //两个异步task同时执行，直到所有task执行完 await才返回
            await Task.WhenAll(t1, t2);
            Console.WriteLine("result:::" + t1.Result + "    " + t2.Result);
        }




        static Task<string> GreetingAsync(string name, int time = 1000)
        {
            return Task.Run<string>(() => {
                Thread.Sleep(time);
                return Greeting(name);
            });
        }

        static string Greeting(string name)
        {
            return "Hello " + name;
        }
    }
}
