using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class EquippableItemBuilder : ItemBuilder
    {
        protected SlotType _slotType;
        public ItemBuilder SetSlotType(SlotType slotType)
        {
            _slotType = slotType;
            return this;
        }
    }
}
