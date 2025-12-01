using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class NotEquipped : ISlotState
    {
        public void Equip(EquipmentSlot slot, EquippableItem item)
        {
            slot.CurrentItem = item;
            slot.SetState(new Equipped());
            Console.WriteLine($"{slot.Type} is equipped with {item.Name}");
        }
        public void Unequip(EquipmentSlot slot)
        {
            Console.WriteLine($"{slot.Type} is already unequipped");
        }
        public string GetState() => "Not equipped";
    }
}
