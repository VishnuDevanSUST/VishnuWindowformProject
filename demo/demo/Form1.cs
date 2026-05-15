using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Inventory.UI;
namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadDashboard();
            LoadItems();
            ApplyHighlight();
            lblTotalItems.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTotalQty.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblLowStock.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblExpired.Font = new Font("Segoe UI", 12, FontStyle.Bold);

           
        }

        private void ApplyHighlight()
{
    foreach (DataGridViewRow row in dataGridView1.Rows)
    {
        if (row.IsNewRow) continue;

        if (row.Cells["ExpiryDate"].Value != DBNull.Value)
        {
            DateTime expiryDate;
            if (DateTime.TryParse(row.Cells["ExpiryDate"].Value.ToString(), out expiryDate))
            {
                int daysLeft = (expiryDate - DateTime.Now).Days;

                if (daysLeft < 0)
                {
                    row.Cells["ExpiryDate"].Style.BackColor = Color.Red;
                    row.Cells["ExpiryDate"].Style.ForeColor = Color.White;
                }
                else if (daysLeft <= 7)
                {
                    row.Cells["ExpiryDate"].Style.BackColor = Color.Orange;
                }
            }
        }

        
        if (row.Cells["qty"].Value != DBNull.Value)
        {
            int qty;
            if (int.TryParse(row.Cells["qty"].Value.ToString(), out qty))
            {
                if (qty < 7)
                {
                    row.Cells["qty"].Style.BackColor = Color.Red;
                    row.Cells["qty"].Style.ForeColor = Color.White;
                }
                else if (qty < 15)
                {
                    row.Cells["qty"].Style.BackColor = Color.Yellow;
                }
            }
        }
    }
}


        private void txtQty_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        
        }

        private void Add_Click(object sender, EventArgs e)
        {
            string name = txtItem.Text;

            DateTime expirydate = dateTimePicker1.Value;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Item name cannot be blank space or null");
                return;
            }

            int qty;
            if (!int.TryParse(txtQty.Text, out qty))
            {
                MessageBox.Show("Quantity must be a number and should be greater than 0." + "Validation Error");
                return;
            }
            if (qty <= 0)
            {
                MessageBox.Show("The quantity should be greater than 0 ");
                return;

            }
            if (expirydate < DateTime.Today)
            {
                MessageBox.Show("Dont enter the past date");
                return;
            
            }


            InventoryManager call = new InventoryManager();
            call.AddItem(name, qty, expirydate);

            var items = call.GetItems();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = items;

            MessageBox.Show("Data added");

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            InventoryManager call = new InventoryManager();

            var items = call.GetItems();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = items;


            comboBox1.DataSource = items;
            comboBox1.DisplayMember = "Item_name";
            comboBox1.ValueMember = "Item_name";
            ApplyHighlight();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string itemName = comboBox1.Text;

                int qty;
                if (!int.TryParse(textBox1.Text, out qty) || qty <= 0)
                {
                    MessageBox.Show("Enter valid quantity");
                    return;
                }

                InventoryManager manager = new InventoryManager();
                manager.UpdateStock(itemName, qty, "OUT");

                MessageBox.Show("Stock removed successfully");

                button1_Click(null, null);
            }
            catch (InsufficientStockException ex)
            {
                MessageBox.Show(ex.Message, "Stock Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {

            string itemName = comboBox1.Text;

            int qty;
            if (!int.TryParse(textBox1.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Enter valid quantity");
                return;
            }

            DataLayer.UpdateStock(itemName, qty, "IN");

            MessageBox.Show("Stock added");

            
            button1_Click(null, null);

        
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }
        private void LoadDashboard()
        {
            InventoryManager manager = new InventoryManager();
            DataTable dt = manager.GetStockSummary();

            if (dt.Rows.Count > 0)
            {
                lblTotalItems.Text = "Total Items: " + dt.Rows[0]["TotalItems"].ToString();
                lblTotalQty.Text = "Total Quantity: " + dt.Rows[0]["TotalQuantity"].ToString();
                lblLowStock.Text = "Low Stock Items: " + dt.Rows[0]["LowStockItems"].ToString();
                lblExpired.Text = "Expired Items: " + dt.Rows[0]["ExpiredItems"].ToString();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void LoadItems()
        {
            InventoryManager manager = new InventoryManager();
            DataTable dt = manager.GetItems();
            dataGridView1.DataSource = dt;


        }

        private void lblTotalItems_Click(object sender, EventArgs e)
        {
           

        }

        private void bthistory_Click(object sender, EventArgs e)
        {
            InventoryManager call = new InventoryManager();

            var items = call.GetHistory();

            dataGridView2.DataSource = null;
            dataGridView2.DataSource = items;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow) continue;

                if ( row.Cells["OperationType"].Value != DBNull.Value)
                {


                    string optype = Convert.ToString(row.Cells["OperationType"].Value);
                        if (optype == "IN")
                        {
                            row.Cells["OperationType"].Style.BackColor = Color.Green;
                            row.Cells["OperationType"].Style.ForeColor = Color.White;
                        }
                        else 
                        {
                            row.Cells["OperationType"].Style.BackColor = Color.Red;
                        }
                    
                }


                
            }

        }
        }
    }

