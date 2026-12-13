using RequestConsumer.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer
{
    public class MessageSender : Work, IExecutable
    {
        private string _httpDomain = string.Empty;
        private string _httpMethod = string.Empty;

        public MessageSender(eMessage message)
            : base(message)
        {
        }

        public MessageSender(eMessage message, Action<eMessage> workFinishedCallback, string HttpDomain, string HttpMethod)
            : base(message, workFinishedCallback)
        {
            this._httpDomain = HttpDomain;
            this._httpMethod = HttpMethod;
        }

        public override bool Execute()
        {
            var sw = new System.Diagnostics.Stopwatch();
            var startTime = DateTime.UtcNow;
            var result = false;
            ThirdPartyResult ret = new ThirdPartyResult();

            try
            {

                RequestSendingAdaptor rsa = new RequestSendingAdaptor();
                ret = rsa.PostMethod(_httpDomain, _httpMethod, message.Message);

                if (ret != null)
                {
                    if (ret.IsSuccess)
                    {
                        message.ProcessingMsgId = ret.SPId;
                        message.MessageStatus = (int)MessageStatus.SentSuccess;

                        result = true;
                    }
                    else
                    {
                        message.ProcessingMsgId = string.Concat(Guid.NewGuid().ToString() + GlobalConsts.MessageSPIdUnknown + "-0");
                        message.MessageStatus = (int)MessageStatus.SentFailed;
                    }
                }
                else
                {
                    message.ProcessingMsgId = string.Concat(Guid.NewGuid().ToString() + GlobalConsts.MessageSPIdUnknown + "-1");
                    message.MessageStatus = (int)MessageStatus.SentFailed;
                }

            }
            catch (Exception ex)
            {

            }

            //TO-DO check if the message is success, or will not add to the tracklist.
            if (WorkFinished != null)
            {
                WorkFinished(message);
            }
            
            return result;
        }
    }
}
