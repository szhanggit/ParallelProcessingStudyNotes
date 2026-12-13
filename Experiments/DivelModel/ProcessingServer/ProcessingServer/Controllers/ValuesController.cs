using ProcessingServer.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ProcessingServer.Controllers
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

        // POST api/values
        public Result Post(ReceiveModel mes)
        {
            Result res = new Result {
                IsSuccess = false,
                SPId = null,
                SPStatus = "Processing",
                ExtensionInfo = null
            };

            if (!string.IsNullOrEmpty(mes.Message))
            {
                string SPId = Guid.NewGuid().ToString();
                DataProvider.AddReceviedMessage(mes.Message, SPId);
                res.IsSuccess = true;
                res.SPId = SPId;
            }

            return res;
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
