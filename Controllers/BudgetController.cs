using Expensesproject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Expensesproject.Controllers
{
    public class BudgetController : Controller
    {
        // GET: Budget

            public ActionResult AddBudget()
            {
                return View();
            }

            [HttpPost]
            public ActionResult AddBudget(BudgetModel obj)
            {
                obj.UserId = Convert.ToInt32(Session["UserId"]);

                ExpenseRepository repo = new ExpenseRepository();
                repo.AddBudget(obj);

                return RedirectToAction("ViewExpenses", "Expense");
            }
        }
    }