using Expensesproject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;

namespace Expensesproject.Controllers
{
    public class RegisterController : Controller
    {
 
            public ActionResult AddCheck()
            {
                return View();
            }


        [HttpPost]
        public ActionResult AddCheck(RegisterModel obj)
        {
            if (ModelState.IsValid)
            {
                RegisterRepository obj1 = new RegisterRepository();
                obj1.AddCheck(obj);
                return RedirectToAction("Login", "Login");
            }

            return View();
        }
            public ActionResult Success()
             {
            return View();

            }

        
    }
}
