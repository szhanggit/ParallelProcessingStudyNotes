using ServerJob.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace ServerJob.Controllers
{
    public class ValuesController : ApiController
    {
        IScheduleService _scheduleService = null;
        public ValuesController()
        {
            _scheduleService = new ScheduleService();
        }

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
            Post:	http://localhost:54555/api/Values/
            Body	->	raw	(JSON)
            {"BatchName":"DeleteDirtyData"}
            Headers
            Content-Type:application/json         
         */
        public IHttpActionResult Post(RequestDto req)
        {
            (new Thread(() =>
            {
                _scheduleService.ExcuteScheduleJobAPI(req.BatchName);

            })).Start();

            return Ok();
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
