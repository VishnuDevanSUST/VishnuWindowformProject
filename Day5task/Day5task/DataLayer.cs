using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace Inventory.UI
{
    public static class DataLayer
    {
        static string connectionString = "Server=localhost;Database=Inventory;User Id=vishnu;Password=password@123;";

        public static void SaveItem(string name, int qty, DateTime expirydate)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "insert into winfeature (Item_name, qty, ExpiryDate) values (@name, @qty, @exp)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@exp", expirydate);

                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        public static  DataTable GetItems()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "select Item_name, qty, ExpiryDate from winfeature";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter reader = new SqlDataAdapter(cmd);
                reader.Fill(dt);

                
            }

            return dt;
        }
        public static int GetCurrentStock(string itemName)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT qty FROM winfeature WHERE Item_name = @name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", itemName);

                object result = cmd.ExecuteScalar();

                if (result != null)
                    return Convert.ToInt32(result);

                return 0;
            }
        }
        public static void UpdateStock(string itemName, int qty, string type)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string query = "";

                    if (type == "IN")
                    {
                        query = "UPDATE winfeature SET qty = qty + @qty WHERE Item_name = @name";
                    }
                    else if (type == "OUT")
                    {
                        query = "UPDATE winfeature SET qty = qty - @qty WHERE Item_name = @name";
                    }

                    SqlCommand cmd = new SqlCommand(query, con, transaction);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@name", itemName);

                    cmd.ExecuteNonQuery();

                    // ✅ Commit
                    transaction.Commit();
                }
                catch
                {
                    // ❌ Rollback on failure
                    transaction.Rollback();
                    throw;
                }
            }
        }

    }
}