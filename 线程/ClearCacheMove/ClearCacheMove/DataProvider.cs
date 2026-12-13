using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearCacheMove
{
    public static class DataProvider
    {
        private static ConcurrentDictionary<int, IDictionary<string, object>> voucherStockInfoDictionary = new ConcurrentDictionary<int, IDictionary<string, object>>();//缓存

        public static string GetVoucherStockTableName(int programId)
        {
            IDictionary<string, object> dic = GetVoucherStockInfo(programId);
            if (dic != null)
            {
                return dic["VoucherStockTableName"].ToString();
            }
            return null;
        }

        private static IDictionary<string, object> GetVoucherStockInfo(int programId)
        {
            if (voucherStockInfoDictionary.ContainsKey(programId))
            {
                IDictionary<string, object> value;
                voucherStockInfoDictionary.TryGetValue(programId, out value);
                return value;
            }

            IDictionary<string, object> dic;
            using (SqlConnection conn = new SqlConnection("server=172.22.62.8;database=TW_EV_UAT_MOVE;uid=TW_EV_UAT_MOVE;pwd=4C7#a4F01Bd*a3;"))
            {
                dic = conn.MO_Query(SqlStringManager.QueryStockInfo, new { programId = programId }).FirstOrDefault() as IDictionary<string, object>;
            }
            if (dic != null)
            {
                voucherStockInfoDictionary.TryAdd(programId, dic);
            }
            return dic;
        }

        public static int UpdateVoucherStatusForClearCache(
            int ProductId,
            string AvailableStartDate,
            string AvailableEndDate,
            string ExpiryDate,
            string TaskId,
            int programId)
        {
            string Table = GetVoucherStockTableName(programId);
            ErrorLogManager.LogInfoNoContext($"{TaskId} => Table Name is: {Table}");
            string sql = SqlStringManager.UpdateVoucherStatusForClearCache(Table, ProductId.ToString(), AvailableStartDate, AvailableEndDate, ExpiryDate, TaskId);
            ErrorLogManager.LogInfoNoContext($"{TaskId} => Sql is: {sql}");
            using (SqlConnection conn = new SqlConnection("server=172.22.62.8;database=TW_EV_UAT_MOVE;uid=TW_EV_UAT_MOVE;pwd=4C7#a4F01Bd*a3;"))
            {
                return conn.MO_Query<int>(sql, commandTimeout: DapperHelper.LongTimeout).FirstOrDefault();
            }
        }

        public static bool UpdateVoucherStatusForClearCache2(
            int ProductId,
            string AvailableStartDate,
            string AvailableEndDate,
            string ExpiryDate,
            string TaskId,
            int programId)
        {
            string Table = GetVoucherStockTableName(programId);
            var result = new SqlParameter("@resultParameter", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue };
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Table", Table),
                new SqlParameter("@ProductId", ProductId),
                new SqlParameter("@AvailableStartDate", AvailableStartDate),
                new SqlParameter("@AvailableEndDate", AvailableEndDate),
                new SqlParameter("@ExpiryDate", ExpiryDate),
                new SqlParameter("@TaskId", TaskId),
                result
            };

            SqlHelper sh = new SqlHelper();
            sh.ExecuteNonQuery("spUpdateVoucherStatusForClearCache", parameters.ToArray());

            if ((int)result.Value == 0)
            {
                return true;
            }
            else
            {
                return false;
            }           
        }
    }
}
