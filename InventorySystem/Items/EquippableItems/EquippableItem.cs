using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace InventorySystem
{
    public abstract class EquippableItem : Item, IUpgradable
    {
        public SlotType SlotType { get; protected set; }
        public abstract void Upgrade(int amount);
    }
}
