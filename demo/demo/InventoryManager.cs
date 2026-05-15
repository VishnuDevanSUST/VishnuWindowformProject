    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Data;
 using WindowsFormsApplication1;
    namespace Inventory.UI
    {
        public class InventoryManager
        {
            public void AddItem(string name, int qty, DateTime expirydate)
            {
                DataLayer.SaveItem(name, qty, expirydate);
            }
            public DataTable GetItems()
            {
                return DataLayer.GetItems();
            }
            public DataTable GetStockSummary()
            {
                return DataLayer.GetStockSummary();
            }
            public DataTable GetHistory()
            {
                return DataLayer.Gethistorydata();
            }

            public void UpdateStock(string itemName, int qty, string type)
            {
                if (type == "OUT")
                {
                    int currentStock = DataLayer.GetCurrentStock(itemName);

                    if (qty > currentStock)
                    {
                        throw new InsufficientStockException(
                            "Insufficient stock! Available stock: " + currentStock
                        );
                    }
                }

                DataLayer.UpdateStock(itemName, qty, type);
            }


        }

    }
