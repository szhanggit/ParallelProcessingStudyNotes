using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AwaitAsyncLibrary
{
    /// <summary>
    /// await/async:是个新语法，出现C#5.0   .NetFramework在4.5及以上(CLR4.0)
    ///             是一个语法糖，不是一个全新的异步多线程使用方式，
    ///             (语法糖：就是编译器提供的新功能)
    ///             本身并不会产生新的线程，但是依托于Task而存在，所以程序执行时 也是有多线程的
    ///    
    /// async可以随便添加，可以不用await
    /// await只能出现在task前面，但是方法必须声明async，不能单独出现
    /// 
    /// await/async之后，原本没有返回值的  可以返回Task
    ///                  原本返回 X类型的，可以返回Task<X>
    ///                  一般来说，尽量不要再返回void，因为不能再await
    /// 有点反人类，不过暂时先记住  
    /// 
    /// 分析下执行问题：
    /// 
    /// 线程ID问题---返回值--等待问题
    /// 
    /// 直接去看看到底是怎么玩出来
    /// 常规编程下，我们是同步方法，一个线程，按顺序执行
    /// 为了并发，为了不阻塞线程，会用异步多线程方法，但是执行顺序又是很“奇怪”的，经常要等待才能完成顺序执行
    /// await/async之后，同步的方式编写异步执行代码，细思恐极，挺coooool
    /// await/async只是一个语法糖，下面Eleven将带领大家深入IL 去看看到底是怎么回事儿
    /// 
    /// 
    /// 
    /// </summary>
    public class AwaitAsyncClassNew
    {
        public void Show()
        {
            Console.WriteLine($"This Main Start {Thread.CurrentThread.ManagedThreadId}");
            {
                //this.NoReturn();
            }
            {
                this.ReturnTask();
            }
            Console.WriteLine($"This Main End {Thread.CurrentThread.ManagedThreadId}");
        }

        /// <summary>
        /// 没有返回值--在方法里面开启了一个Task 线程
        /// </summary>
        public void NoReturn()
        {
            Console.WriteLine($"This NoReturn Start {Thread.CurrentThread.ManagedThreadId}");
            Task task = Task.Run(() =>
             {
                 Console.WriteLine($"This NoReturn Task Start {Thread.CurrentThread.ManagedThreadId}");
                 Thread.Sleep(2000);
                 Console.WriteLine($"This NoReturn Task  End {Thread.CurrentThread.ManagedThreadId}");
             });
            //await task;

            ////当task完成后，执行的回调动作
            //task.ContinueWith(t => Console.WriteLine($"This NoReturn End   {Thread.CurrentThread.ManagedThreadId}"));

            Console.WriteLine($"This NoReturn End   {Thread.CurrentThread.ManagedThreadId}");
        }

        public async Task ReturnTask()
        {
            Console.WriteLine($"This ReturnTask Start {Thread.CurrentThread.ManagedThreadId}");//调用线程 执行
            Task task = Task.Run(() =>
            {
                Console.WriteLine($"This ReturnTask Task Start {Thread.CurrentThread.ManagedThreadId}");//Task的子线程完成
                Thread.Sleep(2000);
                Console.WriteLine($"This ReturnTask Task  End {Thread.CurrentThread.ManagedThreadId}");//Task的子线程完成
            });//调用线程发起，启动新线程执行内部动作

            await task;//调用线程回去忙自己的事儿
            Console.WriteLine($"This ReturnTask End   {Thread.CurrentThread.ManagedThreadId}");//Task的子线程完成的    如果没有await 那么应该是调用线程执行
            //可以认为，加了await 就等同于将await后面的代码，包装成一个回调--其实回调的线程具备多种可能性
            await Task.Run(() =>
            {
                Console.WriteLine($"This ReturnTask2 Task Start {Thread.CurrentThread.ManagedThreadId}");//Task的子线程完成
                Thread.Sleep(2000);
                Console.WriteLine($"This ReturnTask2 Task  End {Thread.CurrentThread.ManagedThreadId}");//Task的子线程完成
            });
            Console.WriteLine($"This ReturnTask2 End   {Thread.CurrentThread.ManagedThreadId}");
            //如果再来更多层的await，这个执行顺序，我们心里应该有谱了！
            //可以用同步编码的形式去写异步
        }

        //////我说的不是这种，我是说await右边的代码在嵌套个异步方法，你会发现遇到await,并不会直接返回，除非你调用不是直接开启线程的"异步", 比如调用EF下的 listasync()才会真正返回
        public long ReturnLong()
        {
            Console.WriteLine($"This NoReturn Start {Thread.CurrentThread.ManagedThreadId}");
            long result = 0;
            Task task = Task.Run(() =>
            {
                Console.WriteLine($"This NoReturn Task Start {Thread.CurrentThread.ManagedThreadId}");
                for (int i = 0; i < 1000000000; i++)
                {
                    result += i;
                }
                Console.WriteLine($"This NoReturn Task  End {Thread.CurrentThread.ManagedThreadId}");
                return result;
            });
            //await task;
            Console.WriteLine($"This NoReturn End   {Thread.CurrentThread.ManagedThreadId}");
            return result;
        }

        public async Task<long> ReturnLongAwait()
        {
            Console.WriteLine($"This ReturnLongAwait Start {Thread.CurrentThread.ManagedThreadId}");
            long result = 0;
            await Task.Run(() =>
            {
                Console.WriteLine($"This ReturnLongAwait Task Start {Thread.CurrentThread.ManagedThreadId}");
                for (int i = 0; i < 1000000000; i++)
                {
                    result += i;
                }
                Console.WriteLine($"This ReturnLongAwait Task  End {Thread.CurrentThread.ManagedThreadId}");
                return result;
            });

            Console.WriteLine($"This ReturnLongAwait End   {Thread.CurrentThread.ManagedThreadId}");
            return result;
        }

    }
}
