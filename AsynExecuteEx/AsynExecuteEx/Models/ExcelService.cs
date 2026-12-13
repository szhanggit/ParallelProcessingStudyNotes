using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace AsynExecuteEx.Models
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

        public static void GenerateVoucherList()
        {
            for (int i=0; i<10000; i++)
            {
                Thread.Sleep(20000);
            }
        }
    }
}