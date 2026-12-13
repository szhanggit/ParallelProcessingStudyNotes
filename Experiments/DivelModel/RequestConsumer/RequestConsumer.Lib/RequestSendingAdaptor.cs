using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace RequestConsumer.Lib
{
    public class RequestSendingAdaptor
    {
        public ThirdPartyResult PostMethod(string url, string method, string message)
        {
            ThirdPartyResult response = null;
            RequestModel model = new RequestModel
            {
                Message = message
            };

            var json = JsonConvert.SerializeObject(model);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(url);
                var postTask = client.PostAsync(method, data);
                postTask.Wait();

                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    response = JsonHelper.FromJson<ThirdPartyResult>(readTask.Result);
                    readTask.Wait();
                }
            }

            return response;
        }
    }
}
