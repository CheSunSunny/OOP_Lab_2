using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public enum SlotType
    {
        Head,       // Шлем
        Body,       // Броня
        RightArm,   // Оружие
        LeftArm     // Оружие/щит
    }
    public static class SlotTypes
    {
        public static bool IsWeaponSlot(SlotType slotType)
        {
            return slotType == SlotType.RightArm || slotType == SlotType.LeftArm;
        }
        public static bool IsArmourSlot(SlotType slotType)
        {
            return slotType == SlotType.Head || slotType == SlotType.Body || slotType == SlotType.LeftArm;
        }
    }
}
