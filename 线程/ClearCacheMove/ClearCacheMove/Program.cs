using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ClearCacheMove
{
    class Program
    {
        static void Main(string[] args)
        {
            //Task task1 = new Task(() =>
            //{
            //    Thread.Sleep(4000);
            //    ClearCacheTask cct1 = new ClearCacheTask(5671,
            //                                            "19000101",
            //                                            "39990101",
            //                                            null,
            //                                            "aaaaaa",
            //                                            1);
            //    SingleExecutingPool.Instance.Enqueue(cct1);
            //});

            //Task task2 = new Task(() =>
            //{
            //    Thread.Sleep(3000);
            //    ClearCacheTask cct2 = new ClearCacheTask(5672,
            //                                            "19000101",
            //                                            "39990101",
            //                                            null,
            //                                            "bbbbbbb",
            //                                            1);
            //    SingleExecutingPool.Instance.Enqueue(cct2);
            //});

            //Task task3 = new Task(() =>
            //{
            //    Thread.Sleep(2000);
            //    ClearCacheTask cct3 = new ClearCacheTask(5684,
            //                                        "19000101",
            //                                        "39990101",
            //                                        null,
            //                                        "cccccc",
            //                                        1);
            //    SingleExecutingPool.Instance.Enqueue(cct3);
            //});

            //task1.Start();
            //task2.Start();
            //task3.Start();


            //try
            //{
            //    Task.WaitAll(task1, task2, task3);
            //    Console.WriteLine("End");
            //    Console.ReadKey();
            //}
            //catch (AggregateException ex)
            //{
            //    foreach (Exception inner in ex.InnerExceptions)
            //    {
            //        Console.WriteLine("Exception type {0} from {1}",
            //            inner.GetType(), inner.Source);
            //    }
            //}        

            

            Task task1 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2239, "19000101", "39990101", null, "aaaaaaa", 1);
            });

            Task task2 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2247, "19000101", "39990101", null, "bbbbbbb", 1);
            });

            Task task3 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2165, "19000101", "39990101", null, "cccccc", 1);
            });



            Task task4 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2272, "19000101", "39990101", null, "ddddddd", 1);
            });

            Task task5 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2271, "19000101", "39990101", null, "eeeeeee", 1);
            });

            Task task6 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2270, "19000101", "39990101", null, "fffffff", 1);
            });



            Task task7 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(2263, "19000101", "39990101", null, "ggggggg", 1);
            });

            Task task8 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(3792, "19000101", "39990101", null, "hhhhhhh", 1);
            });

            Task task9 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(3795, "19000101", "39990101", null, "iiiiiii", 1);
            });

            Task task10 = new Task(() =>
            {
                DataProvider.UpdateVoucherStatusForClearCache2(3802, "19000101", "39990101", null, "jjjjjjj", 1);
            });



            task1.Start();
            task2.Start();
            task3.Start();

            task4.Start();
            task5.Start();
            task6.Start();
            task7.Start();
            task8.Start();
            task9.Start();
            task10.Start();

            try
            {
                //Task.WaitAll(task1, task2, task3);
                Task.WaitAll(task1, task2, task3, task4, task5, task6, task7, task8, task9, task10);
                Console.WriteLine("End");
                Console.ReadKey();
            }
            catch (AggregateException ex)
            {
                foreach (Exception inner in ex.InnerExceptions)
                {
                    Console.WriteLine("Exception type {0} from {1}", inner.GetType(), inner.Source);
                }
            }

        }
    }
}
