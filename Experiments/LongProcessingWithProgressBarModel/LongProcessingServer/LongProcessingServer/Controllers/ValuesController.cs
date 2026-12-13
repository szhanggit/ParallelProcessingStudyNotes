using LongProcessingServer.Common;
using LongProcessingServer.Models;
using LongProcessingServer.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

namespace LongProcessingServer.Controllers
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
            Post:	http://localhost:55715/api/Values/
            Body	->	raw	(JSON)
            {"ProviderType":"SMS","ProviderCode":"al0007","TokenGUID":"alsdfjladfjsdf"}
            Headers
            Content-Type:application/json         
         */
        public IHttpActionResult Post(RequestDto req)
        {
            UploadFiles upldFiles = null;
            ResponseDto fileStatus = null;
            string GUIDToken = req.TokenGUID;
            if (string.IsNullOrEmpty(GUIDToken))
            {
                GUIDToken = Guid.NewGuid().ToString();
                upldFiles = new UploadFiles { files = new ResponseDto[1] };
                fileStatus = new ResponseDto { status = ExecuteStatus.Fail.ToString(), ProcessGuid = GUIDToken, type = CommonConsts.ZERO, ResponseCode = "0000" };

                TaskDispatchService.Instance.Enqueue(new LongProcessingHandler
                {
                    Name = GUIDToken,
                    Status = ExecuteStatus.NotStart
                });

                IExecutable executableItem = TaskDispatchService.Instance.QueryStatus(GUIDToken);
                if (executableItem != null)
                {
                    fileStatus.status = executableItem.Status.ToString();

                    switch (executableItem.Status)
                    {
                        case ExecuteStatus.Fail:
                            fileStatus.type = WebConsts.NEGTIVEONE;
                            break;
                        case ExecuteStatus.Finished:
                            FinishCallBack(GUIDToken, fileStatus);
                            break;
                        case ExecuteStatus.NotStart:
                        case ExecuteStatus.Processing:
                            fileStatus.type = CommonConsts.ZERO;
                            fileStatus.progress = WebConsts.ONE;
                            break;
                        default:
                            break;
                    }
                }
            }
            else
            {
                fileStatus = new ResponseDto { status = ExecuteStatus.Fail.ToString(), ProcessGuid = GUIDToken, type = WebConsts.NEGTIVEONE, ResponseCode = "0000" };
                IExecutable executableItem = TaskDispatchService.Instance.QueryStatus(GUIDToken);
                if (executableItem != null)
                {
                    fileStatus.status = executableItem.Status.ToString();
                    fileStatus.progress = executableItem.Percentage.ToString();
                    fileStatus.ProcessGuid = GUIDToken;

                    switch (executableItem.Status)
                    {
                        case ExecuteStatus.Fail:
                            fileStatus.type = WebConsts.NEGTIVEONE;
                            break;
                        case ExecuteStatus.Finished:
                            FinishCallBack(GUIDToken, fileStatus);
                            break;
                        case ExecuteStatus.NotStart:
                        case ExecuteStatus.Processing:
                            fileStatus.type = CommonConsts.ZERO;
                            break;
                        default:
                            break;
                    }
                }
            }



            return Json(fileStatus);
        }

        private void FinishCallBack(string guid, ResponseDto fileStatus)
        {
            //var item = TaskDispatchService.Instance.Retrieve(guid) as LongProcessingHandler;
            //if (item != null && item.ErrorObject.Messages.Count > 0)
            //{
            //    if (string.IsNullOrEmpty(item.ErrorObject.ErrorMessage))
            //    {
            //        item.ErrorObject.ErrorMessage = "Failed to upload";
            //    }
            //}

            fileStatus.progress = "100";
            fileStatus.type = WebConsts.ONE;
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
