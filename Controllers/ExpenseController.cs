using Expensesproject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Expensesproject.Controllers
{
    public class ExpenseController : Controller
    {
        // GET: Expense
        public ActionResult AddExpense()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddExpense(ExpenseModel obj)
        {
            obj.UserId = Convert.ToInt32(Session["UserId"]);

            ExpenseRepository obj1 = new ExpenseRepository();
            obj1.AddExpens(obj);
        
            return View();
    }
        public ActionResult ViewExpenses()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Login");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            ViewBag.TestUser = userId;  

            ExpenseRepository era = new ExpenseRepository();

            var expenses = era.GetExpenses(userId);

            decimal totalExpense = era.GetTotalExpense(userId);
            decimal totalBudget = era.GetBudget(userId);

            decimal remaining = totalBudget - totalExpense;

            ViewBag.TotalExpense = totalExpense;
            ViewBag.TotalBudget = totalBudget;
            ViewBag.Remaining = remaining;

            return View(expenses);
        }
        public ActionResult Delete(int id)
        {
            ExpenseRepository repo = new ExpenseRepository();
            repo.DeleteExpense(id);

            return RedirectToAction("ViewExpenses");
        }
        
        public ActionResult Edit(int id)
        {
            ExpenseRepository repo = new ExpenseRepository();
            ExpenseModel obj = repo.GetExpenseById(id);

            return View(obj);
        }

        
        [HttpPost]
        public ActionResult Edit(ExpenseModel obj)
        {
            ExpenseRepository repo = new ExpenseRepository();
            repo.UpdateExpense(obj);

            return RedirectToAction("ViewExpenses");
        }



    }
}