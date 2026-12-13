using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProcessingServer.Lib
{
    public class DataProvider
    {
        public static int AddReceviedMessage(string Message, string ProcessingMsgId)
        {
            using (SqlConnection conn = new SqlConnection(SqlHelper.MOConnectionString))
            {
                if (string.IsNullOrEmpty(Message) || string.IsNullOrEmpty(ProcessingMsgId))
                {
                    return 0;
                }
                string sql = $@"INSERT dbo.ServerMessageQueue
                                (
                                    Message,
                                    ReceivedDate,
                                    ProcessingMsgId                                    
                                )
                                VALUES
                                (   @Message,
                                    GETDATE(),
                                    @ProcessingMsgId
                                    )";
                return conn.Execute(sql, new { Message, ProcessingMsgId });
            }
        }
    }
}
