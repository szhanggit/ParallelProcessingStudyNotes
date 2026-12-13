using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RequestConsumer
{
    public class WorkHandler : IWorkHandle, IDisposable
    {
        private Task task;
        private bool working;
        private int _threadId;

        public WorkHandler(int id)
        {
            this._threadId = id;
            working = false;
        }

        public int ShowProcessId { get { return _threadId; } }

        private void Process()
        {
            var sw = new System.Diagnostics.Stopwatch();
            while (working)
            {
                try
                {
                    IExecutable work;
                    while (working && MessageDistributor.Default.GetWork(out work))
                    {
                        Console.WriteLine($"WorkHandler {_threadId} Start executing a work");
                        work.Execute();
                        Console.WriteLine($"WorkHandler {_threadId} Finish executing a work");
                    }

                    Thread.Sleep(3000);
                }
                catch (Exception ex)
                {

                }
            }
        }

        public void Begin()
        {
            if (!working)
            {
                working = true;
                task = Task.Factory.StartNew(Process);
            }
        }

        public void End()
        {
            working = false;
        }

        public void Dispose()
        {
        }
    }
}
