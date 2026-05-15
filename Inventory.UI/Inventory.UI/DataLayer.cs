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

        public static void SaveItem(string name, int qty)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "insert into Inventory_Table (Item_name, qty) values (@name, @qty)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@qty", qty);

                cmd.ExecuteNonQuery();
            }
        }

        public static List<Item> GetItems()
        {
            List<Item> items = new List<Item>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "select Item_name, qty from Inventory_Table";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(new Item
                    {
                        ItemName = reader["Item_name"].ToString(),
                        Quantity = Convert.ToInt32(reader["qty"])
                    });
                }
            }

            return items;
        }
    }
}