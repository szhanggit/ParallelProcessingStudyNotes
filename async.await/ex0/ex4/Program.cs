using System;
using System.Threading.Tasks;

/*
 https://www.c-sharpcorner.com/article/async-and-await-in-c-sharp/
     */

namespace ex4
{
    class Program
    {
        static async void Main(string[] args)
        {
            await Method1();
            Method2();
            Console.ReadKey();
        }

        public static async Task Method1()
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    Console.WriteLine(" Method 1");
                    // Do something
                    Task.Delay(100).Wait();
                }
            });
        }


        public static void Method2()
        {
            for (int i = 0; i < 25; i++)
            {
                Console.WriteLine(" Method 2");
                // Do something
                Task.Delay(100).Wait();
            }
        }
    }
}
