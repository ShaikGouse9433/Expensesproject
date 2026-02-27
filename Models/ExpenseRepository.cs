using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Expensesproject.Models
{
    public class ExpenseRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ConnectionString;

        public void AddExpens(ExpenseModel obj)
        {


            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_AddExpens", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", obj.UserId);
            cmd.Parameters.AddWithValue("@ExpenseType", obj.ExpenseType);

            cmd.Parameters.AddWithValue("@Amount", obj.Amount);
            cmd.Parameters.AddWithValue("@ExpenseDate", obj.ExpenseDate);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

        }

        public List<ExpenseModel> GetExpenses(int userId)
        {


            SqlConnection cn = new SqlConnection(constr);
                List<ExpenseModel> obj = new List<ExpenseModel>();
              SqlCommand cmd = new SqlCommand("sp_GetExpenses", cn);
              cmd.CommandType = CommandType.StoredProcedure;
               cmd.Parameters.AddWithValue("@UserId", userId);
                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        obj.Add(new ExpenseModel
                        {
                            ExpenseId = Convert.ToInt32(dr["ExpenseId"]),
                            ExpenseType = dr["ExpenseType"].ToString(),
                            Amount = Convert.ToDecimal(dr["Amount"]),
                            ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"])
                        });
                    }
                    cn.Close();
            return obj;
        }
        public void AddBudget(BudgetModel obj)
        {
            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_AddBudget", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserId", obj.UserId);
            cmd.Parameters.AddWithValue("@TotalBudget", obj.TotalBudget);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();
        }
        public decimal GetBudget(int userId)
        {
            decimal budget = 0;
            SqlConnection cn = new SqlConnection(constr);

            SqlCommand cmd = new SqlCommand("sp_GetBudget", cn);
                
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    cn.Open();
                    var result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        budget = Convert.ToDecimal(result);
            cn.Close();
            return budget;
        }
        public decimal GetTotalExpense(int userId)
        {
            decimal total = 0;

            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_GetTotalExpenses", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", userId);

            cn.Open();
            var result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
                total = Convert.ToDecimal(result);

            cn.Close();

            return total;
        }
        public void DeleteExpense(int expenseId)
        {
            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_DeleteExpense", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ExpenseId", expenseId);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();
        }
        public ExpenseModel GetExpenseById(int id)
        {
            ExpenseModel obj = new ExpenseModel();

            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand(
   "SELECT * FROM Expens WHERE ExpenseId=@id", cn);

            cmd.Parameters.AddWithValue("@id", id);

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.ExpenseId = Convert.ToInt32(dr["ExpenseId"]);
                obj.ExpenseType = dr["ExpenseType"].ToString();
                obj.Amount = Convert.ToDecimal(dr["Amount"]);
                obj.ExpenseDate = Convert.ToDateTime(dr["ExpenseDate"]);
            }

            cn.Close();
            return obj;
        }
        public void UpdateExpense(ExpenseModel obj)
        {
            SqlConnection cn = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_UpdateExpense", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ExpenseId", obj.ExpenseId);
            cmd.Parameters.AddWithValue("@ExpenseType", obj.ExpenseType);
            cmd.Parameters.AddWithValue("@Amount", obj.Amount);
            cmd.Parameters.AddWithValue("@ExpenseDate", obj.ExpenseDate);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();
        }

    }
}