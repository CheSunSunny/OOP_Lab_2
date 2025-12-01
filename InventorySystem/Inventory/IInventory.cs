using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public interface IInventory
    {
        IReadOnlyList<Item> GetItems();
        void AddItem(Item item);
        bool RemoveItem(Item item);
        bool HasItem(Item item);
        void GetInfo();
    }
}
