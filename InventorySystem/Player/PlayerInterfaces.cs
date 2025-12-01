using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public interface IInventoryKeeper
    {
        void AddItemToInventory(Item item);
        bool HasItemInInventory(Item item);
        void GetInventoryInfo();
    }

    public interface IEquippable
    {
        void EquipItem(EquippableItem item);
        void UnequipSlot(SlotType slotType);
        EquippableItem? GetEquippedItem(SlotType slotType);
        void GetEquipmentInfo();

    }
    public interface IItemUser
    {
        void UseItem(UsableItem item);
    }
    public interface IHasFeatures
    {
        void GetFeatures();
    }
    public interface IUpgrader
    {
        void UpgradeItem(Item item, int amount);
    }
}
