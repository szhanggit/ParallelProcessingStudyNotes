using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Q15
{
    class Program
    {
        public delegate string ComineDel(string a, int b);
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Main method start executing, Main thread Id: ", Thread.CurrentThread.ManagedThreadId);

                Console.Write("Please input your name: ");
                string name = Console.ReadLine();
                Console.Write("Please input your age: ");
                int age = Convert.ToInt32(Console.ReadLine());

                ComineDel CD = new ComineDel(PersonMsg);
                AsyncCallback AC = new AsyncCallback(Complete);
                CD.BeginInvoke(name, age, AC, DateTime.Now);

                Console.Write("Please input the nick name of the little dog: ");
                string nickname = Console.ReadLine();
                Console.Write("Please input the weight of the little dog: ");
                int weight = Convert.ToInt32(Console.ReadLine());
                CD = new ComineDel(DogMsg);
                AC = new AsyncCallback(Complete);
                CD.BeginInvoke(nickname, weight, AC, DateTime.Now);

                Console.Write("Please input the name of the city: ");
                string cityname = Console.ReadLine();
                Console.Write("Please input the population of the city: ");
                int number = Convert.ToInt32(Console.ReadLine());
                CD = new ComineDel(CityMsg);
                AC = new AsyncCallback(Complete);
                CD.BeginInvoke(cityname, number, AC, DateTime.Now);
                Console.WriteLine("\n\t============Other operations of the main thread============");
                Console.ReadLine();
            }
            catch (FormatException e)
            {
                Console.WriteLine("Exception: {0}", e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: {0}", e.Message);
            }
        }

        static void Complete(IAsyncResult IA)
        {
            Console.WriteLine("\t==========The completion of delegate callback.============");
            Console.WriteLine("The thread Id: {0}", Thread.CurrentThread.ManagedThreadId);
            AsyncResult AR = (AsyncResult)IA;
            DateTime time = (DateTime)AR.AsyncState;
            ComineDel CD = (ComineDel)AR.AsyncDelegate;
            string txt = CD.EndInvoke(IA);
            Console.WriteLine("The return result is {0}.", txt);
            Console.WriteLine("Start executing time: {0}", time);
            DateTime now = DateTime.Now;
            Console.WriteLine("End executing time: {0}", now);
        }

        static string PersonMsg(string a, int b)
        {
            string msg = string.Format("[{0}] age is [{1}].", a, b);
            Thread.Sleep(50000);
            Console.WriteLine("\nPersonMsg starts executing，and thread id is {0}.", Thread.CurrentThread.ManagedThreadId);
            return msg;
        }

        static string DogMsg(string a, int b)
        {
            string msg = string.Format("Little dog [{0}] weight is [{1}] KG.", a, b);
            Thread.Sleep(30000);
            Console.WriteLine("\nDogMsg starts executing，and thread id is {0}.", Thread.CurrentThread.ManagedThreadId);
            return msg;
        }

        static string CityMsg(string a, int b)
        {
            string msg = string.Format("[{0}] city population is [{1}].", a, b);
            Thread.Sleep(8000);
            Console.WriteLine("\nCityMsg starts executing，and thread id is {0}.", Thread.CurrentThread.ManagedThreadId);
            return msg;
        }
    }
}
