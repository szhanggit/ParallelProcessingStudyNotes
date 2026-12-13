using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace PageChildThread.Models
{
    public class ExcelService
    {
        private static Task excutingTask;
        public static void AsynExecute(Action action)
        {
            if (excutingTask == null || excutingTask.IsCompleted)
            {
                excutingTask = Task.Factory.StartNew(action);
            }
        }

        public static void GenerateVoucherList(int Signal)
        {
            for (int i = 0; i < 100; i++)
            {
                Thread.Sleep(5000);
            }            
        }
    }
}