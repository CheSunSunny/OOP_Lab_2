using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class UsableItemBuilder : ItemBuilder
    {
        protected bool _multipleUse;
        public UsableItemBuilder SetMultipleUse(bool multipleUse)
        {
            _multipleUse = multipleUse;
            return this;
        }
    }
}
