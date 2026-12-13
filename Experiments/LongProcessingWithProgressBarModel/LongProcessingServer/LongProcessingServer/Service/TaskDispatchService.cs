using LongProcessingServer.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace LongProcessingServer.Service
{
    public sealed class TaskDispatchService
    {
        private static readonly Lazy<TaskDispatchService> instance = new Lazy<TaskDispatchService>(() => new TaskDispatchService(), LazyThreadSafetyMode.ExecutionAndPublication);
        private object lockObj;

        private TaskDispatchService()
        {
            List = new List<IExecutable>();
            lockObj = new object();
        }

        static TaskDispatchService() { }

        internal static TaskDispatchService Instance
        {
            get
            {
                return instance.Value;
            }
        }

        private List<IExecutable> List { get; set; }

        internal void Enqueue(IExecutable executableItem)
        {
            lock (lockObj)
            {
                if (!List.Any(q => q.Name == executableItem.Name))
                {
                    List.Add(executableItem);
                    Task.Run(() => executableItem.Execute());
                }
            }
        }

        internal IExecutable QueryStatus(string name)
        {
            IExecutable item = null;

            lock (lockObj)
            {
                item = List.FirstOrDefault(q => q.Name == name);
            }

            return item;
        }

        internal IExecutable Retrieve(string name)
        {
            IExecutable item = null;

            lock (lockObj)
            {
                item = List.FirstOrDefault(i => i.Name == name);

                if (item != null)
                {
                    List.Remove(item);
                }
            }

            return item;
        }
    }
}