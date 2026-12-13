using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Web;

namespace NotificationReceiver.Models.Notification
{
    public class ProviderBuilder
    {
        private static readonly Lazy<ProviderBuilder> instance = new Lazy<ProviderBuilder>(() => new ProviderBuilder(), LazyThreadSafetyMode.ExecutionAndPublication);
        private ConcurrentDictionary<string, Assembly> assemblies;
        private NotificationProvider notificationProvider;
        private object mutex;

        private ProviderBuilder()
        {
            assemblies = new ConcurrentDictionary<string, Assembly>();
            notificationProvider = ConfigurationCenter.LoadConfiguration();
            mutex = new object();
        }

        public static ProviderBuilder Instance
        {
            get
            {
                return instance.Value;
            }
        }

        public INotification<RQ, RS> Build<RQ, RS>(string name)
        {
            INotification<RQ, RS> service = null;
            Assembly asm = null;
            if (!string.IsNullOrEmpty(name))
            {
                // If Provider's type is common. 
                if (name.StartsWith(GlobalConsts.CC_Common, StringComparison.InvariantCultureIgnoreCase))
                {
                    string[] temp = name.Split('_');
                    if (temp.Length == 4)
                    {
                        name = temp[2].ToString();
                    }
                }

                if (name.StartsWith(GlobalConsts.CC_ByStatus, StringComparison.InvariantCultureIgnoreCase))
                {
                    string[] temp = name.Split('_');
                    if (temp.Length == 4)
                    {
                        name = temp[2].ToString();
                    }
                }

                if (name.StartsWith(GlobalConsts.CC_ByTransaction, StringComparison.InvariantCultureIgnoreCase))
                {
                    string[] temp = name.Split('_');
                    if (temp.Length == 4)
                    {
                        name = temp[2].ToString();
                    }
                }

                var provider = notificationProvider.Providers.Find(p => p.Name == name);
                if (provider != null)
                {
                    try
                    {
                        if (!assemblies.ContainsKey(provider.Assembly))
                        {
                            lock (mutex)
                            {
                                if (!assemblies.ContainsKey(provider.Assembly))
                                {
                                    asm = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, provider.Assembly));
                                    assemblies.TryAdd(provider.Assembly, asm);
                                }
                            }
                        }

                        asm = assemblies[provider.Assembly];

                        if (asm != null)
                        {
                            service = asm.CreateInstance(provider.ReflectionType) as INotification<RQ, RS>;
                            if (service.ExtensionData != null)
                            {
                                service.ExtensionData.Add(CommonConsts.Address, HttpUtility.HtmlEncode(provider.Address.Replace("\u200B", "")));
                                service.ExtensionData.Add(CommonConsts.SecurityKey, provider.SecurityKey);
                                service.ExtensionData.Add(CommonConsts.LINEB2B_ChannelId, provider.XLINEChannelId);
                                service.ExtensionData.Add(CommonConsts.LINEB2B_ChannelSecret, provider.XLINEChannelSecret);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        EventLog.WriteEntry("NotificationService", ex.Message, EventLogEntryType.Error);
                    }
                }

                //#if DEBUG
                if (provider != null && !string.IsNullOrEmpty(provider.UseMockProvider) && provider.UseMockProvider.ToLower() == "true")
                {
                    var mockProvider = notificationProvider.Providers.Find(p => p.Name == CommonConsts.NotificationReceiverSimulator);
                    if (service.ExtensionData != null && service.ExtensionData.ContainsKey(CommonConsts.Address))
                    {
                        service.ExtensionData[CommonConsts.Address] = String.Concat(mockProvider.Address, "_", name);
                    }

                    return service;
                }
                //#endif
            }

            return service;
        }
    }
}