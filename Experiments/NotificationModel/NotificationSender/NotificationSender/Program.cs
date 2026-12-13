using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NotificationSender
{
    class Program
    {
        static void Main(string[] args)
        {
            TestingDataProvider tdp = new TestingDataProvider();
            foreach (string ProviderCode in tdp.DataList())
            {
                Task task0 = new Task((obj) => (new Sender()).PostMethod(obj), new RequestDto
                {
                    ProviderType = "TCT0",
                    ProviderCode = ProviderCode,
                    Params = Guid.NewGuid().ToString()
                });
                Task task1 = new Task((obj) => (new Sender()).PostMethod(obj), new RequestDto
                {
                    ProviderType = "TCT1",
                    ProviderCode = ProviderCode,
                    Params = Guid.NewGuid().ToString()
                });
                Task task2 = new Task((obj) => (new Sender()).PostMethod(obj), new RequestDto
                {
                    ProviderType = "TCT2",
                    ProviderCode = ProviderCode,
                    Params = Guid.NewGuid().ToString()
                });
                Task task3 = new Task((obj) => (new Sender()).PostMethod(obj), new RequestDto
                {
                    ProviderType = "TCT3",
                    ProviderCode = ProviderCode,
                    Params = Guid.NewGuid().ToString()
                });

                task0.Start();
                task1.Start();
                task2.Start();
                task3.Start();

                Thread.Sleep(500);
            }






            // wait for input before exiting
            Console.WriteLine("Main method complete. Press enter to finish.");
            Console.ReadLine();
        }
    }
}
