using System;
using System.Threading.Tasks;
/*
 https://www.dotnetperls.com/async
     */
namespace ex13
{
    class Program
    {
        static void Main(string[] args)
        {
            // Run a Task in the background.
            BackgroundMethod();
            // Run this loop in Main at the same time.
            for (int i = 0; i < 5; i++)
            {
                System.Threading.Thread.Sleep(100);
                Console.WriteLine("::Main::");
            }
        }

        async static void BackgroundMethod()
        {
            // Use a local function.
            void InnerMethod()
            {
                while (true)
                {
                    System.Threading.Thread.Sleep(150);
                    Console.WriteLine("::Background::");
                }
            }
            // Create a new Task and start it.
            // ... Call the local function.
            var task = new Task(() => InnerMethod());
            task.Start();
            await task;
        }
    }
}
