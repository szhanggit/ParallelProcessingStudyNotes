using Dapper;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestGenerator
{
    public class DataProvider
    {
        public int AddRequestMessage(string Message)
        {
            using (SqlConnection conn = new SqlConnection(SqlHelper.MOConnectionString))
            {
                if (string.IsNullOrEmpty(Message))
                {
                    return 0;
                }
                string sql = $@"INSERT dbo.MessageQueue
                                (
                                    Message,
                                    CreatedDate,
                                    MessageStatus                                    
                                )
                                VALUES
                                (   @Message,
                                    GETDATE(),
                                    0
                                    )";
                return conn.Execute(sql, new { Message });
            }
        }

        public void AddRequestMessage(ConcurrentQueue<string> Message)
        {
            var MessageListTypeParameter = new List<SqlDataRecord>();
            var myMetaData = new SqlMetaData[] {
                    new SqlMetaData("Message", SqlDbType.VarChar, 100)
                };

            foreach (string sc in Message)
            {
                var record = new SqlDataRecord(myMetaData);
                record.SetValue(0, sc);
                MessageListTypeParameter.Add(record);
            }

            using (IDbConnection connection = new SqlConnection(SqlHelper.MOConnectionString))
            {
                connection.MO_Query("spAddMessage", new { @MessageList = MessageListTypeParameter.AsTableValuedParameter("MessageListType") }, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
