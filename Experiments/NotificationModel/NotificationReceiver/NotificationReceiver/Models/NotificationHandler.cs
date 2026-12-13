using NotificationReceiver.Models.Notification;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace NotificationReceiver.Models
{
    public class NotificationHandler : IDisposable
    {
        private AutoResetEvent autoEvent;
        private Task task;
        private TimeSpan maxRunningTime;
        private bool isResendNotificationMode;
        private static ConcurrentDictionary<string, Object> syncTokens = new ConcurrentDictionary<string, Object>();

        public NotificationHandler()
        {
            isResendNotificationMode = false;
            Queue = new ConcurrentQueue<NotificationItem>();
            autoEvent = new AutoResetEvent(false);

            if (!TimeSpan.TryParse("00:01:00", out maxRunningTime))
            {
                maxRunningTime = TimeSpan.Parse(GlobalConsts.DefaultMaxRunningTime);
            }

            task = Task.Run(() => ThreadProc());
        }

        public NotificationHandler(bool isResendMode) : this()
        {
            isResendNotificationMode = isResendMode;
        }

        private ConcurrentQueue<NotificationItem> Queue
        {
            get;
            set;
        }

        public int Depth
        {
            get
            {
                return Queue.Count;
            }
        }

        internal void Enqueue(NotificationItem request)
        {
            Queue.Enqueue(request);
            autoEvent.Set();
        }

        private void ThreadProc()
        {
            while (true)
            {
                while (Queue.Count > 0)
                {
                    NotificationItem request = null;

                    if (Queue.TryDequeue(out request))
                    {
                        if (request != null)
                        {
                            if (request.ProviderType.Contains("TCT0"))
                            {
                                ProcessRequest<CarrefourCbonRequestDto>(request);
                            }
                            else
                            {
                                ProcessRequest<MomoRequestDto>(request);
                            }
                        }
                    }
                }
                autoEvent.WaitOne();
            }
        }

        private void ProcessRequest<RQ>(NotificationItem request) where RQ : new()
        {
            INotification<RQ, string> serviceProvider = null;
            BasicRequestDto paramClass = null;
            try
            {
                var ni = DataProvider.QueryNotification(request.Id);
                if (ni.Status == (byte)NotificationStatus.Success) return;

                //var serviceProvider = ProviderBuilder.Instance.Build<RQ, string>(request.ProviderCode);
                //var paramClass = XmlSerializeHelper.Deserialize<RQ>(request.Parameters);

                if (typeof(RQ) == typeof(MomoRequestDto))
                {
                    serviceProvider = (new MomoNotification()) as INotification<RQ, string>;
                    serviceProvider.ExtensionData.Add(CommonConsts.Address, HttpUtility.HtmlEncode(@"http://localhost:63876/api/Momo/".Replace("\u200B", "")));
                    serviceProvider.ExtensionData.Add(CommonConsts.SecurityKey, "asdfasdf");
                    paramClass = new MomoRequestDto();
                }
                else if (typeof(RQ) == typeof(CarrefourCbonRequestDto))
                {
                    serviceProvider = Activator.CreateInstance(typeof(CarrefourCbonNotification)) as INotification<RQ, string>;
                    serviceProvider.ExtensionData.Add(CommonConsts.Address, HttpUtility.HtmlEncode(@"http://localhost:63876/api/CarrefourCbon/".Replace("\u200B", "")));
                    serviceProvider.ExtensionData.Add(CommonConsts.SecurityKey, "asdfasdf");
                    paramClass = new CarrefourCbonRequestDto();
                }

                paramClass.ActionDate = DateTime.Now.ToShortDateString();
                paramClass.CheckSum = request.Parameters;
                paramClass.Status = 1;
                paramClass.VoucherNo = request.ProviderCode;
                paramClass.ProgramCode = "00001";

                var tokenSource = new CancellationTokenSource();
                CancellationToken token = tokenSource.Token;

                var isComplete = Task.Factory.StartNew(() =>
                {//~\System.Threading.Tasks\02 - Task Programming\Listing_08\Listing_08.cs
                    using (token.Register(() =>
                    {
                        ni.Response = GlobalConsts.EX_NotifyTimeout;
                        ni.Status = (byte)NotificationStatus.Failed;
                    }))
                    {
                        if (serviceProvider != null)
                        {
                            string errors;
                            /*https://stackoverflow.com/questions/899629/cast-object-to-t*/
                            if (serviceProvider.ValidateParams((RQ)Convert.ChangeType(paramClass, typeof(RQ)), out errors))
                            {
                                string response;
                                string responseCode;

                                responseCode = serviceProvider.DoNotify((RQ)Convert.ChangeType(paramClass, typeof(RQ)), out response);

                                if (token.IsCancellationRequested)
                                    return;

                                if (responseCode == ResponseCodes.Success)
                                {
                                    ni.Response = responseCode;
                                    ni.Status = (byte)NotificationStatus.Success;
                                }
                                else
                                {
                                    ni.Response = response;
                                    ni.Status = (byte)NotificationStatus.Failed;
                                }
                            }
                            else
                            {
                                ni.Response = errors;
                                ni.Status = (byte)NotificationStatus.Failed;
                            }
                        }
                        else
                        {
                            ni.Response = GlobalConsts.EX_ProviderNotFound;
                            ni.Status = (byte)NotificationStatus.Failed;
                        }
                    }
                }, token).Wait(maxRunningTime);

                if (!isComplete)
                    tokenSource.Cancel();

                if (isResendNotificationMode)
                    ni.TryCount++;

                ni.NotifiedOn = DateTime.Now;
                DataProvider.UpdateNotification(ni);
            }
            catch (Exception ex)
            {
                //logger.Error(ex.Message, ex);
            }
        }

        public void Dispose()
        {
            autoEvent.Dispose();
        }
    }
}