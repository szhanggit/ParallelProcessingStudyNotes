using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MockThirdParty.Models
{
    public class ScriptManager
    {
        public static string InsertThirdPartyItem()
        {
            string sql = @"INSERT INTO [dbo].[ThirdPartyItem] ([ProgramCode], [VoucherNo], [Status], [ActionDate], [CheckSum], [ItemType])
                        VALUES(@ProgramCode, @VoucherNo, @Status, getdate(), @CheckSum, @ItemType)
                        SELECT SCOPE_IDENTITY()";
            return sql;
        }
    }
}