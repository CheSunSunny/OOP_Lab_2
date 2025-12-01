using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Inventory : IInventory
    {
        private List<Item> _items = new List<Item>();
        public IReadOnlyList<Item> GetItems() => _items;
        public void AddItem(Item item)
        {
            _items.Add(item);
        }
        public bool RemoveItem(Item item)
        {
            if (_items.Contains(item) == false) 
                return false;
            return _items.Remove(item);
        }
        public bool HasItem(Item item) => _items.Contains(item);
        public void GetInfo()
        {
            foreach (var item in _items)
            {
                Console.WriteLine(item.GetInfo());
            }
        }
    }
}
