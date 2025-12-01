using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public abstract class ItemBuilder
    {
        protected string _name = string.Empty;
        public ItemBuilder SetName(string name)
        {
            _name = name;
            return this;
        }
    }
}
