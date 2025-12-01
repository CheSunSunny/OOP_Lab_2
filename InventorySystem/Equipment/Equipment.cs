using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Equipment : IEquipment
    {
        private List<EquipmentSlot> _slots;

        public Equipment()
        {
            _slots = new List<EquipmentSlot>
            {
                new EquipmentSlot(SlotType.Head),
                new EquipmentSlot(SlotType.Body),
                new EquipmentSlot(SlotType.RightArm),
                new EquipmentSlot(SlotType.LeftArm)
            };
        }
        public void EquipItem(EquippableItem item)
        {
            EquipmentSlot? slot = _slots.FirstOrDefault(s => s.Type == item.SlotType);
            if (slot != null)
            {
                slot.EquipSlot(item);
            }
        }
        public void UnequipSlot(SlotType slotType)
        {
            EquipmentSlot? slot = _slots.FirstOrDefault(s => s.Type == slotType);
            if (slot != null)
            {
                slot.UnequipSlot();
            }
        }
        public EquippableItem? GetItemFromSlot(SlotType slotType)
        {
            IEquipmentSlot? slot = _slots.FirstOrDefault(s => s.Type == slotType);
            if (slot != null)
                return slot.GetCurrentItem();
            return null;
        }
        public void GetInfo()
        {
            foreach (var slot in _slots)
            {
                slot.GetInfo();
            }
        }
    }
}
