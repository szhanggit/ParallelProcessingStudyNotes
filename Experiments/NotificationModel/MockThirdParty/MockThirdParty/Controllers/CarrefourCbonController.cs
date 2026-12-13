using MockThirdParty.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MockThirdParty.Controllers
{
    public class CarrefourCbonController : ApiController
    {
        /*
            Post:	http://localhost:63876/api/CarrefourCbon/
            Body	->	raw	(JSON)
            {"ProgramCode":"00001","VoucherNo":"AL0008","Status":"1", "CheckSum":"asdfadfasdf"}
            Headers
            Content-Type:application/json         
         */
        public IHttpActionResult Post(CarrefourCbonRequestDto req)
        {
            try
            {
                var nt = new ThirdPartyItem()
                {
                    ProgramCode = req.ProgramCode,
                    VoucherNo = req.VoucherNo,
                    Status = req.Status,
                    CheckSum = req.CheckSum,
                    ItemType = "Carrefour"
                };
                DataProvider.InsertThirdPartyItem(nt);


                var response = new CarrefourCbonResponseDto()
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
