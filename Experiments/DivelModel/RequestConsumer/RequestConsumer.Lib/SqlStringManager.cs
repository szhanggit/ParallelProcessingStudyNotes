using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer.Lib
{
    public class SqlStringManager
    {
        public static string LoadMessageSQL(int size)
        {
            string sql = $"select top({size}) * from [dbo].[MessageQueue] with(nolock) " +
                         $"where MessageStatus = 0;";
            return sql;
        }

        public static string UpdateMessageStatus()
        {
            string sql = $"update MessageQueue set MessageStatus = @Status, ProcessingMsgId = @SPId " +
                $"where Id = @Id;";

            return sql;
        }
    }
}
