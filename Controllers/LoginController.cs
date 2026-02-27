using Expensesproject.Models;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Expensesproject.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                LoginRepository repo = new LoginRepository();

                int userId = repo.ValidateUser(obj.Username, obj.Password);

                if (userId > 0)
                {
                    Session["UserId"] = userId;
                    Session["Username"] = obj.Username;

                    return RedirectToAction("ViewExpenses", "Expense");
                }
                else
                {
                    ViewBag.Message = "Invalid username or password";
                    return View();
                }
            }

            return View();
        }
        public ActionResult Success()
        {
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Login");
        }
    }
}