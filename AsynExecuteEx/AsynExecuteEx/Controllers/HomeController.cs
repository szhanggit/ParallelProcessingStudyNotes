using AsynExecuteEx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AsynExecuteEx.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ExcelService.AsynExecute(() => ExcelService.GenerateVoucherList());
            //ExcelService.GenerateVoucherList();
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}