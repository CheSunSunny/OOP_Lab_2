using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public interface IEquipmentSlot
    {
        void EquipSlot(EquippableItem item);
        void UnequipSlot();
        EquippableItem? GetCurrentItem();
        string GetInfo();
    }
}
