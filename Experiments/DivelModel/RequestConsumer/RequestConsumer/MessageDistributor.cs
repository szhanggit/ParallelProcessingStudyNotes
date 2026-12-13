using RequestConsumer.Lib;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RequestConsumer
{
    public class MessageDistributor : IMessageDistributor, IDisposable
    {
        private static readonly Lazy<MessageDistributor> instance = new Lazy<MessageDistributor>(() => new MessageDistributor(), LazyThreadSafetyMode.ExecutionAndPublication);
        private ConcurrentQueue<eMessage> mailQueue;
        private List<IWorkHandle> workHandles;
        private Timer timer;
        private int period, maxThreadNumber, maxMessageNumber, trackPeriod, loading, msflag;
        private object mutex;
        private string ServerDomain = string.Empty;
        private string PostMethod = string.Empty;
        private int ProcessSize = 0;

        private MessageDistributor()
        {
            mailQueue = new ConcurrentQueue<eMessage>();
            workHandles = new List<IWorkHandle>();
            mutex = new object();

            ServerDomain = "ServerDomain".ConfigStringValue();
            PostMethod = "PostMethod".ConfigStringValue();
            ProcessSize = "ProcessSize".ConfigIntValue(0);

            period = 120 * 100;
            maxThreadNumber = Environment.ProcessorCount * 2;
            maxMessageNumber = 25000;
            trackPeriod = 60;

            for (int i = 0; i < maxThreadNumber; i++)
            {
                var workHandle = new WorkHandler(i+1);
                workHandles.Add(workHandle);
            }

            timer = new Timer(LoadMessage, null, Timeout.Infinite, period);
        }

        public static IMessageDistributor Default
        {
            get
            {
                return instance.Value;
            }
        }

        public void Start()
        {
            Console.WriteLine("System has been initialized.");
            foreach (var workHandle in workHandles)
            {
                workHandle.Begin();
            }
            timer.Change(0, period);
        }

        public void Stop()
        {
            timer.Change(Timeout.Infinite, period);
            foreach (var workHandle in workHandles)
            {
                workHandle.End();
            }
        }

        public void ReloadMessage()
        {
            LoadMessage(null);
        }

        private void LoadMessage(object state)
        {
            List<string> MessageList = new List<string>();
            List<eMessage> messageList = null;
            try
            {
                Console.WriteLine("Start loading message into queue.");
                messageList = DataProvider.LoadMessage(ProcessSize);
                if (messageList != null && messageList.Count > 0)
                {
                    messageList.ForEach(m => { mailQueue.Enqueue(m); MessageList.Add(m.Message); });
                    DataProvider.UpdateMessageProcessDate(MessageList);
                }
                Console.WriteLine("Message has been loaded into queue.");
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void TestLoadMessage()
        {
            LoadMessage(new object());
        }

        public bool GetWork(out IExecutable work)
        {
            work = null;
            eMessage msg = null;
            Console.WriteLine($"{mailQueue.Count} messages are in queue now.");
            if (mailQueue.TryDequeue(out msg))
            {
                work = new MessageSender(msg, SendFinishedCallback, ServerDomain, PostMethod);
                return true;
            }

            return false;
        }

        private void SendFinishedCallback(eMessage message)
        {
            if (message != null)
            {
                Console.WriteLine($"Start executing callback");
                DataProvider.UpdateMessageStatus(message);
                Console.WriteLine($"Finish executing callback");
            }            
        }

        public void Dispose()
        {
            timer.Dispose();
        }
    }
}
