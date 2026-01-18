using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace WebApplicationMVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            
            
            return View();
        }
     

        [HttpPost]
        public ActionResult Index(string Name, int Age, string PhoneNumber, string Email, string Password, string Gender, string Country, string Note, bool AcceptTerm)
        {
            // Đưa các giá trị nhận được vào ViewBag để hiển thị lại trong view
            ViewBag.Name = Name;
            ViewBag.Age = Age;
            ViewBag.PhoneNumber = PhoneNumber;
            ViewBag.Email = Email;
            ViewBag.Password = Password;
            ViewBag.Gender = Gender;
            ViewBag.Country = Country;
            ViewBag.Note = Note;
            ViewBag.AcceptTerm = AcceptTerm ? "Accepted" : "Not accepted";

            return View();
        }


    }
}