using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace InventorySystem
{
    public class Armour : EquippableItem
    {
        public int Defence { get; set; }
        public Armour(string name, SlotType slotType, int defence)
        {
            if (!SlotTypes.IsArmourSlot(slotType))
            {
                throw new ArgumentException($"{slotType} не для брони", nameof(slotType));
            }
            if (defence < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(defence), "Защита не может быть отрицательной");
            }
            Name = name;
            SlotType = slotType;
            Defence = defence;
        }
        public override void Upgrade(int amount)
        {
            Defence += amount;
        }
        public override string GetInfo() => $"Броня: \"{Name}\", защита: \"{Defence}\"";
    }
}

