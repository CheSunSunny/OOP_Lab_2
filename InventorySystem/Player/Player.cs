using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Player : IInventoryKeeper, IEquippable, IItemUser, IHasFeatures, IUpgrader
    {
        public int Health { get; set; }
        public int Mana { get; set; }
        public int Strength { get; set; }
        public int Experience { get; set; }

        private IInventory _inventory = new Inventory();
        private IEquipment _equipment = new Equipment();
        public void AddItemToInventory(Item item)
        {
            _inventory.AddItem(item);
        }
        public bool HasItemInInventory(Item item)
        {
            if (_inventory.HasItem(item)) { return true; } return false;
        }
        public void GetInventoryInfo()
        {
            Console.WriteLine("---Содержимое инвентаря---");
            _inventory.GetInfo();
        }
        public void EquipItem(EquippableItem item)
        {
            if (_inventory.HasItem(item))
            {
                var currentItem = _equipment.GetItemFromSlot(item.SlotType);
                if (currentItem != null)
                {
                    _inventory.AddItem(currentItem);
                }
                _equipment.EquipItem(item);
                _inventory.RemoveItem(item);
            }
        }
        public void UnequipSlot(SlotType slotType)
        {
            var currentItem = _equipment.GetItemFromSlot(slotType);
            if (currentItem != null)
            {
                _inventory.AddItem(currentItem);
            }
            _equipment.UnequipSlot(slotType);
        }
        public EquippableItem? GetEquippedItem(SlotType slotType)
        {
            return _equipment.GetItemFromSlot(slotType);
        }
        public void GetEquipmentInfo()
        {
            Console.WriteLine("---Текущая экипировка---");
            _equipment.GetInfo();
        }
        public void GetFeatures()
        {
            Console.WriteLine("---Текущие характеристики---");
            Console.WriteLine($"Здоровье: {Health}");
            Console.WriteLine($"Мана: {Mana}");
            Console.WriteLine($"Сила: {Strength}");
        }
        public void UseItem(UsableItem item)
        {
            if (_inventory.HasItem(item))
            {
                item.Use(this);
            }
            if (!item.MultipleUse)
            {
                _inventory.RemoveItem(item);
            }
        }
        public void UpgradeItem(Item item, int amount)
        {
            if (_inventory.HasItem(item))
            {
                if (item is IUpgradable upgradableItem)
                {
                    upgradableItem.Upgrade(amount);
                }
                
            }
        }
    }
}
