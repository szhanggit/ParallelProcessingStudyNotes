using NotificationReceiver.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace NotificationReceiver.Controllers
{
    public class ValuesController : ApiController
    {
        // GET api/values
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/values/5
        public string Get(int id)
        {
            return "value";
        }

        /*
            Post:	http://localhost:54659/api/Values/
            Body	->	raw	(JSON)
            {"ProviderType":"SMS","ProviderCode":"al0007","Params":"alsdfjladfjsdf"}
            Headers
            Content-Type:application/json         
         */
        public IHttpActionResult Post(RequestDto req)
        {
            Task<IHttpActionResult> task = new Task<IHttpActionResult>(() => { return this.ProcessRequest(req); });
            task.Start();
            return task.GetAwaiter().GetResult();
            //return ProcessRequest(req);
        }
        /*
         !!!When the process on the receiver end is too long, on receiver end, have to use task.Start().
         Otherwise, receiver will get nothing!!!
             */

        private IHttpActionResult ProcessRequest(RequestDto req)
        {
            try
            {
                Thread.Sleep(50000);

                var nt = new NotificationItem()
                {
                    CreatedOn = DateTime.Now,
                    Parameters = req.Params,
                    ProviderCode = req.ProviderCode,
                    ProviderType = req.ProviderType,
                    Status = (byte)NotificationStatus.Initialized
                };
                DataProvider.InsertNotification(nt);
                NotificationPoolService.Instance.GetOne().Enqueue(nt);

                var response = new ResponseDto()
                {
                    ResponseCode = "0000"
                };

                return Json(response);
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }
        }

        // PUT api/values/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/values/5
        public void Delete(int id)
        {
        }
    }
}
