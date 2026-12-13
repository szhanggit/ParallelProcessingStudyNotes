using System;
using System.Threading.Tasks;
/*
 https://www.dotnetperls.com/async
     */
namespace ex14
{
    class Program
    {
        static void Main(string[] args)
        {
            BackgroundMethod();
        }

        async static void BackgroundMethod()
        {
            await Task.Run(() => Console.WriteLine("X"));
        }
    }
}
