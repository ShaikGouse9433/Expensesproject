using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace Expensesproject.Models
{
    public class ExpenseModel
    {
        
          public int ExpenseId { get; set; }

        [Required(ErrorMessage ="UserId required")]
         public int UserId { get; set; }

        [Required(ErrorMessage = "Expense type  required")]

        public string ExpenseType { get; set; }

        [Required(ErrorMessage = "Amount required")]

        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Expense date required")]

        public DateTime ExpenseDate { get; set; }
        
    }
}