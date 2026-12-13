using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ruanmou.AwaitAsync.ConsoleProject
{
    /// <summary>
    /// 1 await/async语法和使用
    /// 2 反编译IL解读和状态机模式
    /// 3 使用await/async的建议
    /// 
    /// 前面几次课如果不是那么熟悉的，建议找课堂的助教老师获取一下视频代码
    /// await/async：
    /// 一个使用方面的 
    /// 一个是原理方面
    /// await/async 开发中已经在用的  刷个1  没有的刷个2
    /// 
    /// 学习新东西，把它变成你们熟悉的东西，然后学习起来就轻松一些
    /// 
    /// 今天的课程大有收获，大开眼界的，刷个666
    /// 如果需要今天的代码+反编译工具的，可以找课堂的助教老师获取一下
    /// 如果对这个还有疑问的，185-7280-2691，然后拉到群里交流
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("欢迎来到.Net高级班体验课，今天Eleven老师为大家带来的是await/async");
                //{
                //    new AwaitAsyncLibrary.AwaitAsyncClassNew().Show();
                //}
                {
                    AwaitAsyncLibrary.AwaitAsyncILSpy.Show();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.Read();
        }
    }
}
