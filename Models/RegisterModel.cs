using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Expensesproject.Models
{
    public class RegisterModel
    {
        
            public int UserId { get; set; }

        [Required(ErrorMessage = "Username required")]
            public string Username { get; set; }

        [Required(ErrorMessage = "Email required")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Password required")]
        public string Password { get; set; }

        [Required(ErrorMessage = "ConfirmPassword required")]
        public string CPassword { get; set; }


    }
}