using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public abstract class UsableItem : Item
    {
        public bool MultipleUse { get; protected set; }
        public abstract void Use(Player player);
    }
}
