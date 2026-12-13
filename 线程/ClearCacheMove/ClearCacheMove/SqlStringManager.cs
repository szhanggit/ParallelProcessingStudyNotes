using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearCacheMove
{
    internal class SqlStringManager
    {
        internal const string QueryStockInfo = "select VoucherStockTableName,ShortUrlPrefix from ProgramVoucherRoute where ProgramId = @programId";

        internal static string UpdateVoucherStatusForClearCache(
            string Table,
            string ProductId,
            string AvailableStartDate,
            string AvailableEndDate,
            string ExpiryDate,
            string TaskId)
        {
            string InsertVoucherUpdateBufferScript = string.Empty;
            string PrepareDeleteVoucherScript = string.Empty;
            string UpdateStockScript = string.Empty;

            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(ExpiryDate))
            {
                InsertVoucherUpdateBufferScript = $"insert into VoucherUpdateBuffer (ProgramId, VoucherNumber, TaskId) " +
                    $"select v.ProgramId, v.VoucherNumber, '{TaskId}' as TaskId from Voucher v with(nolock) " +
                    $"inner join VoucherReservationBatch vrb with(nolock) on v.ReservationBatchId = vrb.Id " +
                    $"inner join Product p with(nolock) on v.ProductId = p.Id " +
                    $"where v.ProductId = '{ProductId}' AND v.[Status] = 256 AND vrb.AvailableStartDate = '{AvailableStartDate}' " +
                    $"AND vrb.AvailableEndDate = '{AvailableEndDate}' AND (case when p.RequireExpiryDate = 1 then v.ExpiryDate else vrb.ExpiryDate end is null OR case when p.RequireExpiryDate = 1 then v.ExpiryDate else vrb.ExpiryDate end > '2999-01-01');";
                PrepareDeleteVoucherScript = $"insert into TempVoucherBuffer (VoucherNumber, ProgramId, TaskId) select v.VoucherNumber, v.ProgramId, '{TaskId}' as TaskId from Voucher v with(nolock) " +
                    $"inner join VoucherReservationBatch vrb with(nolock) on v.ReservationBatchId = vrb.Id inner join Product p with(nolock) on v.ProductId = p.Id " +
                    $"where v.ProductId = '{ProductId}' AND v.[Status] = 256 AND vrb.AvailableStartDate = '{AvailableStartDate}' " +
                    $"AND vrb.AvailableEndDate = '{AvailableEndDate}' AND (case when p.RequireExpiryDate = 1 then v.ExpiryDate else vrb.ExpiryDate end is null OR case when p.RequireExpiryDate = 1 then v.ExpiryDate else vrb.ExpiryDate end > '2999-01-01');";
                UpdateStockScript = $"update stock set stock.StockStatus = 0 from {Table} stock with(nolock) " +
                    $"inner join VoucherReservationBatch vrb with(nolock) on stock.ReservationBatchId = vrb.Id " +
                    $"inner join VoucherUpdateBuffer buf with(nolock) on stock.VoucherNumber = buf.VoucherNumber " +
                    $"AND stock.ProgramId = buf.ProgramId inner join Product p with(nolock) on stock.ProductId = p.Id where stock.ProductId = '{ProductId}' AND stock.StockStatus = 1 " +
                    $"AND vrb.AvailableStartDate = '{AvailableStartDate}' AND vrb.AvailableEndDate = '{AvailableEndDate}' " +
                    $"AND (case when p.RequireExpiryDate = 1 then stock.ExpiryDate else vrb.ExpiryDate end is null OR case when p.RequireExpiryDate = 1 then stock.ExpiryDate else vrb.ExpiryDate end > '2999-01-01') AND buf.TaskId = '{TaskId}';";
            }
            else
            {
                InsertVoucherUpdateBufferScript = $"insert into VoucherUpdateBuffer (ProgramId, VoucherNumber, TaskId) " +
                    $"select v.ProgramId, v.VoucherNumber, '{TaskId}' as TaskId from Voucher v with(nolock) " +
                    $"inner join VoucherReservationBatch vrb with(nolock) on v.ReservationBatchId = vrb.Id " +
                    $"inner join Product p with(nolock) on v.ProductId = p.Id " +
                    $"where v.ProductId = '{ProductId}' AND v.[Status] = 256 AND vrb.AvailableStartDate = '{AvailableStartDate}' " +
                    $"AND vrb.AvailableEndDate = '{AvailableEndDate}' AND case when p.RequireExpiryDate = 1 then v.ExpiryDate else vrb.ExpiryDate end = '{ExpiryDate}';";
                PrepareDeleteVoucherScript = $"insert into TempVoucherBuffer (VoucherNumber, ProgramId, TaskId) select v.VoucherNumber, v.ProgramId, '{TaskId}' as TaskId from Voucher v with(nolock) " +
                    $"inner join VoucherReservationBatch vrb with(nolock) on v.ReservationBatchId = vrb.Id inner join Product p with(nolock) on v.ProductId = p.Id " +
                    $"where v.ProductId = '{ProductId}' AND v.[Status] = 256 AND vrb.AvailableStartDate = '{AvailableStartDate}' " +
                    $"AND vrb.AvailableEndDate = '{AvailableEndDate}' AND case when p.RequireExpiryDate = 1 then v.ExpiryDate else vrb.ExpiryDate end = '{ExpiryDate}';";
                UpdateStockScript = $"update stock set stock.StockStatus = 0 from {Table} stock with(nolock) " +
                    $"inner join VoucherReservationBatch vrb with(nolock) on stock.ReservationBatchId = vrb.Id " +
                    $"inner join VoucherUpdateBuffer buf with(nolock) on stock.VoucherNumber = buf.VoucherNumber " +
                    $"AND stock.ProgramId = buf.ProgramId inner join Product p with(nolock) on stock.ProductId = p.Id where stock.ProductId = '{ProductId}' AND stock.StockStatus = 1 " +
                    $"AND vrb.AvailableStartDate = '{AvailableStartDate}' AND vrb.AvailableEndDate = '{AvailableEndDate}' " +
                    $"AND case when p.RequireExpiryDate = 1 then stock.ExpiryDate else vrb.ExpiryDate end = '{ExpiryDate}' AND buf.TaskId = '{TaskId}';";
            }

            string DeleteVoucherScript = $"WHILE (1=1) " +
                $"BEGIN " +
                $"update top(1000) TempVoucherBuffer set SessionId = '1' where SessionId is null AND TaskId = '{TaskId}'; " +
                $"update v set v.[Status] = 64 from Voucher v with(nolock) " +
                $"inner join TempVoucherBuffer t with(nolock) on v.VoucherNumber = t.VoucherNumber AND v.ProgramId = t.ProgramId " +
                $"where t.SessionId = '1' AND TaskId = '{TaskId}'; " +
                $"update TempVoucherBuffer set SessionId = '2' where SessionId = '1' AND TaskId = '{TaskId}'; " +
                $"IF(@@ROWCOUNT = 0) " +
                $"BREAK;  " +
                $"END";

            string DeleteVoucherTrustAccountBuffer = $"delete vtbuf from VoucherUpdateBuffer buf with(nolock) inner join Voucher v with(nolock) " +
                $"on buf.ProgramId = v.ProgramId AND buf.VoucherNumber = v.VoucherNumber inner join VoucherTrustAccountBuffer vtbuf with(nolock) " +
                $"on vtbuf.VoucherId = v.Id where buf.TaskId = '{TaskId}';";
            string DeleteVoucherUpdateBufferScript = $"delete from VoucherUpdateBuffer where TaskId = '{TaskId}';";
            string DeleteTempVoucherBufferByTaskIdScript = $"delete from TempVoucherBuffer where TaskId = '{TaskId}'";
            sb.AppendLine(InsertVoucherUpdateBufferScript);
            sb.AppendLine(PrepareDeleteVoucherScript);
            sb.AppendLine(DeleteVoucherScript);
            sb.AppendLine(UpdateStockScript);
            sb.AppendLine(DeleteVoucherTrustAccountBuffer);
            sb.AppendLine(DeleteVoucherUpdateBufferScript);
            sb.AppendLine(DeleteTempVoucherBufferByTaskIdScript);
            string result = sb.ToString();
            string OutWrapper = $"BEGIN TRAN    " +
                $"BEGIN try   {result}    " +
                $"COMMIT TRAN;    " +
                $"select 0    " +
                $"END try  " +
                $"begin catch " +
                $"ROLLBACK TRAN   " +
                $"select - 1  " +
                $"end catch   ";
            return OutWrapper;
        }
    }
}
