using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearCacheMove
{
    public class ClearCacheTask : IExecuable
    {
        private string name;
        private Task task;
        private int ProductId = 1035;
        private string AvailableStartDateColumnValue = "19000101";
        private string AvailableEndDateColumnValue = "39990101";
        private string ExpiryDateColumnValue = null;
        private string TaskId = Guid.NewGuid().ToString("N");
        private int ProgramId = 1;
        public ClearCacheTask(int ProductId, 
            string AvailableStartDateColumnValue, 
            string AvailableEndDateColumnValue,
            string ExpiryDateColumnValue,
            string TaskId,
            int ProgramId)
        {
            this.ProductId = ProductId;
            this.AvailableStartDateColumnValue = AvailableStartDateColumnValue;
            this.AvailableEndDateColumnValue = AvailableEndDateColumnValue;
            this.ExpiryDateColumnValue = ExpiryDateColumnValue;
            this.TaskId = TaskId;
            this.ProgramId = ProgramId;
        }

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public Task Task
        {
            set
            {
                task = value;
            }
        }

        public int Execute()
        {
            return DataProvider.UpdateVoucherStatusForClearCache(
                                    ProductId,
                                    AvailableStartDateColumnValue,
                                    AvailableEndDateColumnValue,
                                    ExpiryDateColumnValue,
                                    TaskId,
                                    ProgramId);
        }
    }
}
