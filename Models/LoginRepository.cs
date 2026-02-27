using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Expensesproject.Models
{
    public class LoginRepository
    {
        string constr = ConfigurationManager
            .ConnectionStrings["getconn"].ConnectionString;

        public int ValidateUser(string Username, string Password)
        {
            int userId = 0;

            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("ap_Login", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Password", Password);

            cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                userId = Convert.ToInt32(dr["UserId"]);
            }

            cn.Close();

            return userId;
        }
    }
}