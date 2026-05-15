using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Inventory.UI
{
    public class Item
    {
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
