using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MockThirdParty.Models
{
    public class DataProvider
    {
        public static void InsertThirdPartyItem(ThirdPartyItem TPItem)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["msgDBConnection"].ConnectionString))
            {
                connection.Open();
                TPItem.Id = DapperHelper.MO_QueryFirstOrDefault<int>(connection
                    , ScriptManager.InsertThirdPartyItem()
                    , new
                    {
                        TPItem.ProgramCode,
                        TPItem.VoucherNo,
                        TPItem.Status,
                        TPItem.CheckSum,
                        TPItem.ItemType
                    });
                connection.Close();
            }
        }
    }
}