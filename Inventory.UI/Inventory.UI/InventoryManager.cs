    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    namespace Inventory.UI
    {
        public class InventoryManager
        {
            public void AddItem(string name, int qty)
            {
                DataLayer.SaveItem(name, qty);
            }
            public List<Item> GetItems()
            {
                return DataLayer.GetItems();
            }

        }
    }
