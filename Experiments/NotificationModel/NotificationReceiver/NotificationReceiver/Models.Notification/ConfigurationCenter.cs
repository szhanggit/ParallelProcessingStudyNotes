using System;
using System.IO;
using System.Threading;

namespace NotificationReceiver.Models.Notification
{
    public class ConfigurationCenter
    {
        internal static NotificationProvider LoadConfiguration()
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, GlobalConsts.ProviderConfigFile);
            var xml = File.ReadAllText(filePath);
            return XmlSerializeHelper.Deserialize<NotificationProvider>(xml);
        }

        internal static T LoadConfiguration<T>(string filename) where T : new()
        {
            var xml = File.ReadAllText(filename);
            return XmlSerializeHelper.Deserialize<T>(xml);
        }
    }
}