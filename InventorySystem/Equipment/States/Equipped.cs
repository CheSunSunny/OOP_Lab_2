using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Equipped : ISlotState
    {
        public void Equip(EquipmentSlot slot, EquippableItem item)
        {
            slot.CurrentItem = item;
            Console.WriteLine($"{slot.Type} is equipped with {item.Name}");
        }
        public void Unequip(EquipmentSlot slot)
        {
            slot.CurrentItem = null;
            slot.SetState(new NotEquipped());
            Console.WriteLine($"{slot.Type} is unequipped");
        }
        public string GetState() => "Equipped";
    }
}
