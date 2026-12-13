using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace NotificationSender
{
    public class Sender
    {
        public void PostMethod(object model)
        {
            if (!(model is RequestDto))
            {
                return;
            }

            Console.WriteLine($"Request at {DateTime.Now}: {((RequestDto)model).ProviderType}-{((RequestDto)model).ProviderCode}");
            var json = JsonConvert.SerializeObject(model as RequestDto);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:54659/api/");
                var postTask = client.PostAsync("Values", data);
                postTask.Wait();

                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsStringAsync();
                    ResponseDto response = JsonHelper.FromJson<ResponseDto>(readTask.Result);
                    Console.WriteLine($"Response at {DateTime.Now}: {((RequestDto)model).ProviderType}-{((RequestDto)model).ProviderCode}");
                    readTask.Wait();
                }
            }            
        }
    }
}
