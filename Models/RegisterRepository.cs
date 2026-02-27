using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;

namespace Expensesproject.Models
{
    public class RegisterRepository
    {
        public void AddCheck(RegisterModel obj)
        {
            string constr =

                ConfigurationManager.ConnectionStrings["getconn"].ConnectionString;
            
            SqlConnection cn=new SqlConnection(constr);
            
            SqlCommand cmd = new SqlCommand("ap_Reg", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", obj.Username);
            cmd.Parameters.AddWithValue("@EmailId", obj.EmailId);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            cmd.Parameters.AddWithValue("@CPassword", obj.CPassword);

               cn.Open();
            cmd.ExecuteNonQuery();

            cn.Close();
     
        }
    }
}