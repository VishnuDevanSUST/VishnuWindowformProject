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
        public static DataTable Gethistorydata()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @" SELECT    f.Item_name,
                                            f.qty,
                                            f.ExpiryDate,
                                            ts.OperationType,
                                            ts.Quantity,
                                            ts.TransactionDate
                                            FROM winfeature AS f
                                            JOIN TransactionHistory AS ts 
                                            ON f.Id = ts.Id";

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
        public static void SaveTransaction(int itemId, string type, int qty)
{
    using (SqlConnection con = new SqlConnection(connectionString))
    {
        con.Open();

        string query = @"INSERT INTO TransactionHistory 
                        (Id, OperationType, Quantity, TransactionDate)
                        VALUES (@id, @type, @qty, GETDATE())";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", itemId);
        cmd.Parameters.AddWithValue("@type", type);
        cmd.Parameters.AddWithValue("@qty", qty);

        cmd.ExecuteNonQuery();
    }
}
        public static int GetItemId(string itemName)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT Id FROM winfeature WHERE Item_name = @name";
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

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Item not found in database");
                    }

                    
                    string idQuery = "SELECT Id FROM winfeature WHERE Item_name = @name";
                    SqlCommand idCmd = new SqlCommand(idQuery, con, transaction);
                    idCmd.Parameters.AddWithValue("@name", itemName);

                    int itemId = Convert.ToInt32(idCmd.ExecuteScalar());

                    
                    string historyQuery = @"INSERT INTO TransactionHistory
                (Id, OperationType, Quantity, TransactionDate)
                VALUES (@id, @type, @qty, GETDATE())";

                    SqlCommand historyCmd = new SqlCommand(historyQuery, con, transaction);
                    historyCmd.Parameters.AddWithValue("@id", itemId);
                    historyCmd.Parameters.AddWithValue("@type", type);
                    historyCmd.Parameters.AddWithValue("@qty", qty);

                    historyCmd.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Transaction failed: " + ex.Message);
                }
            }
        }
        public static DataTable GetStockSummary()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
        SELECT 
            COUNT(*) AS TotalItems,
            SUM(qty) AS TotalQuantity,
            SUM(CASE WHEN qty <= 5 THEN 1 ELSE 0 END) AS LowStockItems,
            SUM(CASE WHEN ExpiryDate < GETDATE() THEN 1 ELSE 0 END) AS ExpiredItems
        FROM winfeature";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                
                da.Fill(dt);
            }

            return dt;
        }

    }
}