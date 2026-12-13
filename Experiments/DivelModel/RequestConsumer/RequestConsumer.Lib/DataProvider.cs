using Dapper;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer.Lib
{
    public class DataProvider
    {
        public DataProvider()
        {

        }

        public static List<eMessage> LoadMessage(int size)
        {
            // TODO: convert to SP?
            using (SqlConnection conn = new SqlConnection(SqlHelper.MOConnectionString))
            {
                return (List<eMessage>)conn.Query<eMessage>(SqlStringManager.LoadMessageSQL(size));
            }
        }

        public static void UpdateMessageProcessDate(List<string> list)
        {
            var MessageListTypeParameter = new List<SqlDataRecord>();
            var myMetaData = new SqlMetaData[] {
                    new SqlMetaData("Message", SqlDbType.VarChar, 100)
                };

            foreach (string sc in list)
            {
                var record = new SqlDataRecord(myMetaData);
                record.SetValue(0, sc);
                MessageListTypeParameter.Add(record);
            }

            using (IDbConnection connection = new SqlConnection(SqlHelper.MOConnectionString))
            {
                connection.MO_Query("spUpdateMessageProcessDate", new { @MessageList = MessageListTypeParameter.AsTableValuedParameter("MessageListType") }, commandType: CommandType.StoredProcedure);
            }
        }

        public static int UpdateMessageStatus(eMessage message)
        {
            int Status = message.MessageStatus;
            string SPId = message.ProcessingMsgId;
            long Id = message.Id;

            using (SqlConnection conn = new SqlConnection(SqlHelper.MOConnectionString))
            {
                if (message == null)
                {
                    return 0;
                }

                return conn.Execute(SqlStringManager.UpdateMessageStatus(), new { Status, SPId, Id });
            }
        }
    }
}
