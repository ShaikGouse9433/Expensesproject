using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Expensesproject.Models
{
    public class BudgetModel
    {
        public int BudgetId { get; set; }
        public int UserId { get; set; }
        public decimal TotalBudget { get; set; }
    }
}