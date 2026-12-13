using MockThirdParty.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MockThirdParty.Controllers
{
    /*
        Post:	http://localhost:63876/api/Momo/
        Body	->	raw	(JSON)
        {"ProgramCode":"00001","VoucherNo":"AL0007","Status":"1", "CheckSum":"asdfadfasdf"}
        Headers
        Content-Type:application/json         
     */
    public class MomoController : ApiController
    {
        // POST api/values
        public IHttpActionResult Post(MomoRequestDto req)
        {
            try
            {
                var nt = new ThirdPartyItem()
                {
                    ProgramCode = req.ProgramCode,
                    VoucherNo = req.VoucherNo,
                    Status = req.Status,
                    CheckSum = req.CheckSum,
                    ItemType = "Momo"
                };
                DataProvider.InsertThirdPartyItem(nt);


                var response = new MomoResponseDto()
                {
                    returnCode = "0000",
                    returnMessage = "Success"
                };

                return Json(response);
            }
            catch (Exception ex)
            {
                return InternalServerError();
            }
        }
    }
}
