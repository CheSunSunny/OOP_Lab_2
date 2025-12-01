using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public interface IEquipment
    {
        void EquipItem(EquippableItem item);
        void UnequipSlot(SlotType slotType);
        EquippableItem? GetItemFromSlot(SlotType slotType);
        void GetInfo();
    }
}
