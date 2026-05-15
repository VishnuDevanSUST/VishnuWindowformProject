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
            dataGridView1.RowPrePaint += dataGridView1_RowPrePaint;
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
{
    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

    if (row.Cells["ExpiryDate"].Value != null)
    {
        DateTime expiryDate = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
        DateTime today = DateTime.Now;

        int daysLeft = (expiryDate - today).Days;

        if (daysLeft < 0)
        {
            
            row.DefaultCellStyle.BackColor = Color.Red;
            row.DefaultCellStyle.ForeColor = Color.White;
        }
        else if (daysLeft <= 7)
        {
           
            row.DefaultCellStyle.BackColor = Color.Orange;
        }
        else
        {
            
            row.DefaultCellStyle.BackColor = Color.White;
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
        }
    }

