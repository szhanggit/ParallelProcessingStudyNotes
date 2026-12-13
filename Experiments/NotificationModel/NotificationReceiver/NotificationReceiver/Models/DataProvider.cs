using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models
{
    public class DataProvider
    {
        public static void InsertNotification(NotificationItem notificationItem)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["msgDBConnection"].ConnectionString))
            {
                connection.Open();
                notificationItem.Id = DapperHelper.MO_QueryFirstOrDefault<long>(connection
                    , ScriptManager.InsertNotificationItem()
                    , new
                    {
                        notificationItem.Status,
                        notificationItem.ProviderType,
                        notificationItem.ProviderCode,
                        notificationItem.Parameters,
                        notificationItem.CreatedOn,
                        notificationItem.TryCount,
                        notificationItem.SyncToken
                    });                
                connection.Close();
            }
        }

        public static NotificationItem QueryNotification(long id)
        {
            NotificationItem ni = null;
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["msgDBConnection"].ConnectionString))
            {
                connection.Open();
                ni = DapperHelper.MO_QueryFirstOrDefault<NotificationItem>(connection
                    , ScriptManager.QueryNotification()
                    , new {id});
                connection.Close();
            }

            return ni;
        }

        public static void UpdateNotification(NotificationItem notificationItem)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["msgDBConnection"].ConnectionString))
            {
                connection.Open();
                notificationItem.Id = DapperHelper.MO_Execute(connection
                    , ScriptManager.UpdateNotification()
                    , new
                    {
                        notificationItem.Status,
                        notificationItem.ProviderType,
                        notificationItem.ProviderCode,
                        notificationItem.Parameters,
                        notificationItem.CreatedOn,
                        notificationItem.TryCount,
                        notificationItem.SyncToken
                    });
                connection.Close();
            }
        }
    }
}