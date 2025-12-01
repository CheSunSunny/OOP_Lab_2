using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public abstract class Item
    {
        public string Name { get; protected set; } = string.Empty;
        public abstract string GetInfo();
    }
}
