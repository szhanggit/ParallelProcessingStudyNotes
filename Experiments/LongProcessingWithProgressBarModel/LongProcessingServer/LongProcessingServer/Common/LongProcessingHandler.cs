using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;

namespace LongProcessingServer.Common
{
    public class LongProcessingHandler : IExecutable
    {
        public string Name { get; set; }
        public ExecuteStatus Status { get; set; }
        public float Percentage { get; set; }
        public ErrorObject ErrorObject { get; private set; }
        public LongProcessingHandler()
        {
            ErrorObject = new ErrorObject();
        }
        public void Execute()
        {
            try
            {
                Status = ExecuteStatus.Processing;
                Percentage = 0f;
                int row = 0;
                for(int i=0; i<100; i++)
                {
                    row = i;
                    Thread.Sleep(2000);
                    Percentage = (float)i / (float)100 * 100;
                }

                if (false)
                {
                    ErrorObject.Messages.Add(new ErrorMessage
                    {
                        Message = "ProgramNotExist",
                        Source = "LineNumberWithDetail",
                        SourceParameters = new object[1] { row }
                    });
                }
            }
            catch (Exception)
            {
                Status = ExecuteStatus.Fail;
                Percentage = 100f;
            }

            Percentage = 100f;
            Status = Status == ExecuteStatus.Processing ? ExecuteStatus.Finished : Status;
        }
    }
}