using System;
using System.Threading.Tasks;
/*
 https://www.dotnetperls.com/async
     */
namespace ex12
{
    class Program
    {
        static void Main(string[] args)
        {
            // Call async method 10 times.
            for (int i = 0; i < 10; i++)
            {
                Run2Methods(i);
            }
            // The calls are all asynchronous, so they can end at any time.
            Console.ReadLine();
        }

        static async void Run2Methods(int count)
        {
            // Run a Task that calls a method, then calls another method with ContinueWith.
            int result = await Task.Run(() => GetSum(count)).ContinueWith(task => MultiplyNegative1(task));
            Console.WriteLine("Run2Methods result: " + result);
        }

        static int GetSum(int count)
        {
            // This method is called first, and returns an int.
            int sum = 0;
            for (int z = 0; z < count; z++)
            {
                sum += (int)Math.Pow(z, 2);
            }
            return sum;
        }

        static int MultiplyNegative1(Task<int> task)
        {
            // This method is called second, and returns a negative int.
            return task.Result * -1;
        }
    }
}
