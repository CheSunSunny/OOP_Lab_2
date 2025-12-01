using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public interface ISlotState
    {
        public void Equip(EquipmentSlot slot, EquippableItem item);
        public void Unequip(EquipmentSlot slot);
        public string GetState();
    }
}
