using Differ_ViewBag_ViewData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Differ_ViewBag_ViewData.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            ViewData["Message1"] = "Data comes from ViewData";
            ViewBag.Message2 = "Data comes from ViewBag";


            ViewData["CurrentDate1"] = DateTime.Now.ToString();
            ViewBag.CurrentDate2= DateTime.Now.ToString();


            string[] game = { "Hockey", "Football", "Baseball", "Badmnton" };
            ViewData["GamesArrays1"] = game;
            ViewBag.GamesArray2 = game;

            Employee e = new Employee();
            e.EmpId = 11;
            e.EmpName = "N.T.Duong";
            e.EmpAge = 26;

            ViewData["Employee1"] = e;
            ViewBag.Employee2 = e;

            
           return View();
        }
    }
}