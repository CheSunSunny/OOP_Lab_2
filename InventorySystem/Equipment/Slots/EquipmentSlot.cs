using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class EquipmentSlot : IEquipmentSlot
    {
        public SlotType Type { get; private set; }
        public EquippableItem? CurrentItem { get; set; } = null;

        private ISlotState _state = new NotEquipped();
        public EquipmentSlot(SlotType slotType) => Type = slotType;
        public void SetState(ISlotState state)
        {
            _state = state;
        }
        public void EquipSlot(EquippableItem item)
        {
            if (Type==item.SlotType)
            _state.Equip(this, item);
        }
        public void UnequipSlot()
        {
            _state.Unequip(this);
        }
        public EquippableItem? GetCurrentItem()
        {
            return CurrentItem;
        }
        public string GetInfo() => $"{Type}: {(CurrentItem?.GetInfo() ?? "none")}";
    }
}
