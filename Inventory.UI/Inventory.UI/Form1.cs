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

            InventoryManager call = new InventoryManager();
            call.AddItem(name, qty);

            var items = call.GetItems();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = items;

            MessageBox.Show("Data added");

        }
    }
}
