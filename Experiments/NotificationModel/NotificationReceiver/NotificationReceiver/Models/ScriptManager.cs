using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NotificationReceiver.Models
{
    public class ScriptManager
    {
        public static string InsertNotificationItem()
        {
            string sql = @"INSERT INTO [dbo].[NotificationItem] ([Status], [ProviderType], [ProviderCode], [Parameters], [CreatedOn], [TryCount], [SyncToken])
                                                                     VALUES(@Status, @ProviderType, @ProviderCode, @Parameters, @CreatedOn, @TryCount, @SyncToken)

                                                                     SELECT SCOPE_IDENTITY()";
            return sql;
        }

        public static string QueryNotification()
        {
            string sql = @"SELECT * FROM NotificationItem WITH (NOLOCK) WHERE Id = @Id";
            return sql;
        }

        public static string UpdateNotification()
        {
            string sql = @"UPDATE NotificationItem
                           SET Response = @Response
                           ,Status = @Status
                           ,NotifiedOn = @NotifiedOn
                           ,TryCount = @TryCount
                           WHERE Id = @Id";
            return sql;
        }
    }
}