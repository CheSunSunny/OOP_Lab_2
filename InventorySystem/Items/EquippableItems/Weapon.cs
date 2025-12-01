using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Weapon : EquippableItem
    {
        public int Damage { get; set; } = 0;
        public Weapon(string name, SlotType slotType, int damage)
        {
            if (!SlotTypes.IsWeaponSlot(slotType))
            {
                throw new ArgumentException($"{slotType} не для оружия", nameof(slotType));
            }
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), "Защита не может быть отрицательной");
            }
            Name = name;
            SlotType = slotType;
            Damage = damage;
        }
        public override void Upgrade(int amount)
        {
            Damage += amount;
        }
        public override string GetInfo() => $"Оружие: \"{Name}\", урон: \"{Damage}\"";
    }
}