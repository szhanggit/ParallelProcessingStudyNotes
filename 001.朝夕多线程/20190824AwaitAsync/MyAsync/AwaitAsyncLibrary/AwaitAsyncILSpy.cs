using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AwaitAsyncLibrary
{
    /// <summary>
    /// 单独的类---反编译
    /// 
    /// IL里面没有async和await，就是常规代码
    /// 首先实例化状态，状态是-1，然后去执行task前面的，启动线程去执行task
    /// 判断完成没？没有就把状态重置到0，让线程递归调用下；自己return了，回去继续自己的使命
    /// 
    /// 子线程递归回去再次执行状态机动作，包括完成自己的后续动作
    /// 如果再遇到await，又把状态重置为-1,然后再继续
    /// 
    /// 状态机状态切换+递归，就能支持无限层级await
    /// 
    /// yield
    /// </summary>
    public class AwaitAsyncILSpy
    {
        /// <summary>
        /// 没有await async的 没有任何变化
        /// </summary>
        public static void Show()
        {
            Console.WriteLine($"start1 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");
            Async();
            Console.WriteLine($"aaa2 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");
        }
        /// <summary>
        /// 
        /// </summary>
        public static async void Async()
        {
            Console.WriteLine($"ddd5 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");
            await Task.Run(() =>
            {
                Thread.Sleep(500);
                Console.WriteLine($"bbb3 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");
            });
            Console.WriteLine($"ccc4 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");

            //await Task.Run(() =>
            //{
            //    Thread.Sleep(500);
            //    Console.WriteLine($"eee3 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");
            //});
            //Console.WriteLine($"fff4 {Thread.CurrentThread.ManagedThreadId.ToString("00")}");
        }
    }


}
