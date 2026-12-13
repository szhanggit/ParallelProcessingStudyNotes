using System;
using System.Threading;
using System.Runtime.Remoting.Messaging;

namespace ThreadTest
{
    public class ThreadTest
    {
        //https://stackoverflow.com/questions/1047662/what-is-asynccallback
        public delegate string ComineDel(string a, int b);
        public static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Main方法开始执行，主线程ID为{0}", Thread.CurrentThread.ManagedThreadId);
                Console.Write("请输入这个人的名字：");
                string name = Console.ReadLine();
                Console.Write("请输入这个人的年龄：");
                int age = Convert.ToInt32(Console.ReadLine());

                ComineDel CD = new ComineDel(PersonMsg);
                AsyncCallback AC = new AsyncCallback(Complete);
                CD.BeginInvoke(name, age, AC, DateTime.Now);

                Console.Write("请输入这只小狗的昵称：");
                string nickname = Console.ReadLine();
                Console.Write("请输入这只小狗的体重：");
                int weight = Convert.ToInt32(Console.ReadLine());
                CD = new ComineDel(DogMsg);
                AC = new AsyncCallback(Complete);
                CD.BeginInvoke(nickname, weight, AC, DateTime.Now);

                Console.Write("请输入城市名称：");
                string cityname = Console.ReadLine();
                Console.Write("请输入这座城市的人口数量：");
                int number = Convert.ToInt32(Console.ReadLine());
                CD = new ComineDel(CityMsg);
                AC = new AsyncCallback(Complete);
                CD.BeginInvoke(cityname, number, AC, DateTime.Now);
                Console.WriteLine("\n\t=========================主线程中其它操作========================\n");
                Console.ReadLine();
            }
            catch (FormatException e)
            {
                Console.WriteLine("异常信息：{0}", e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("异常信息：{0}", e.Message);
            }
        }

        public static void Complete(IAsyncResult IA)
        {
            Console.WriteLine("\t================================委托调用方法执行完成=====================================");
            Console.WriteLine("所完成发放的线程ID为{0}", Thread.CurrentThread.ManagedThreadId);
            AsyncResult AR = (AsyncResult)IA;
            DateTime time = (DateTime)AR.AsyncState;
            ComineDel CD = (ComineDel)AR.AsyncDelegate;
            string txt = CD.EndInvoke(IA);
            Console.WriteLine("所调用方法返回的结果为：{0}", txt);
            Console.WriteLine("这个方法开始执行的时间为：{0}", time);
            DateTime now = DateTime.Now;
            Console.WriteLine("这个方法结束执行的时间为：{0}", now);
        }

        public static string PersonMsg(string a, int b)
        {
            string msg = string.Format("[{0}]的年龄是[{1}]", a, b);
            Thread.Sleep(50000);
            Console.WriteLine("\nPersonMsg 方法开始执行，其线程ID为{0}", Thread.CurrentThread.ManagedThreadId);
            return msg;
        }

        public static string DogMsg(string a, int b)
        {
            string msg = string.Format("小狗 [{0}] 的体重是[{1}] KG", a, b);
            Thread.Sleep(30000);
            Console.WriteLine("\nDogMsg方法开始执行，其线程ID为{0}", Thread.CurrentThread.ManagedThreadId);
            return msg;
        }

        public static string CityMsg(string a, int b)
        {
            string msg = string.Format("[{0}]城市的人口数量是[{1}]", a, b);
            Thread.Sleep(8000);
            Console.WriteLine("、年CityMsg方法开始执行，其线程ID为{0}", Thread.CurrentThread.ManagedThreadId);
            return msg;
        }
    }
}
