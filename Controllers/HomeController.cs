using System;
using System.Collections.Generic;
using System.Web.Mvc;
using ELearning.Data;
using ELearning.Models;

namespace ELearning.Controllers
{
    public class HomeController : Controller
    {
        private readonly ELearningContext _context = new ELearningContext();

        public ActionResult Index()
        {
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
