using Moq;
using Xunit;
using System.Collections.Generic;
using InventorySystem;

namespace Tests
{
    public class UnitTestPlayer
    {
        [Fact]
        public void AddItemToInventoryTest()
        {
            // Arrange
            var player = new Player();
            var item = new Mock<Item>().Object;

            // Act
            player.AddItemToInventory(item);

            // Assert
            Assert.True(player.HasItemInInventory(item));
        }

        [Fact]
        public void EquipItem_WhenItemInInventory_ShouldEquipAndRemoveFromInventory()
        {
            // Arrange
            var player = new Player();
            var weapon = new Weapon("Меч", SlotType.RightArm, 10);
            player.AddItemToInventory(weapon);

            // Act
            player.EquipItem(weapon);

            // Assert
            Assert.False(player.HasItemInInventory(weapon));
            Assert.Equal(weapon, player.GetEquippedItem(SlotType.RightArm));
        }
        [Fact]
        public void EquipItem_WhenSlotOccupied_ShouldReturnOldItemToInventory()
        {
            // Arrange
            var player = new Player();
            var oldWeapon = new Weapon("Старый меч", SlotType.RightArm, 5);
            var newWeapon = new Weapon("Новый меч", SlotType.RightArm, 10);

            player.AddItemToInventory(oldWeapon);
            player.AddItemToInventory(newWeapon);
            player.EquipItem(oldWeapon);

            // Act
            player.EquipItem(newWeapon);

            // Assert
            Assert.True(player.HasItemInInventory(oldWeapon));
            Assert.Equal(newWeapon, player.GetEquippedItem(SlotType.RightArm));
        }
        [Fact]
        public void EquipItem_WhenItemNotInInventory_ShouldNotEquip()
        {
            // Arrange
            var player = new Player();
            var weapon = new Weapon("Меч", SlotType.RightArm, 10);

            // Act
            player.EquipItem(weapon);

            // Assert
            Assert.Null(player.GetEquippedItem(SlotType.RightArm));
        }
        [Fact]
        public void UnequipSlot_ShouldReturnItemToInventory()
        {
            // Arrange
            var player = new Player();
            var weapon = new Weapon("Меч", SlotType.RightArm, 10);
            player.AddItemToInventory(weapon);
            player.EquipItem(weapon);

            // Act
            player.UnequipSlot(SlotType.RightArm);

            // Assert
            Assert.True(player.HasItemInInventory(weapon));
            Assert.Null(player.GetEquippedItem(SlotType.RightArm));
        }
        [Fact]
        public void UnequipSlot_WhenSlotEmpty_ShouldDoNothing()
        {
            // Arrange
            var player = new Player();

            // Act & Assert
            var exception = Record.Exception(() => player.UnequipSlot(SlotType.RightArm));
            Assert.Null(exception);
        }
        [Fact]
        public void UseItem_WithPotion_ShouldApplyEffects()
        {
            // Arrange
            var player = new Player { Health = 50, Mana = 30, Strength = 10 };
            var potion = new Potion("Зелье здоровья", addHealth: 20);
            player.AddItemToInventory(potion);

            // Act
            player.UseItem(potion);

            // Assert
            Assert.Equal(70, player.Health);
            Assert.False(player.HasItemInInventory(potion));
        }

        [Fact]
        public void UseItem_WithMultipleUseItem_ShouldNotRemoveFromInventory()
        {
            // Arrange
            var player = new Player();
            var questItem = new QuestItem("Ключ", "Найти сокровище", multipleUse: true);
            player.AddItemToInventory(questItem);

            // Act
            player.UseItem(questItem);

            // Assert
            Assert.True(player.HasItemInInventory(questItem));
        }
        [Fact]
        public void UseItem_WhenItemNotInInventory_ShouldNotUse()
        {
            // Arrange
            var player = new Player { Health = 50 };
            var potion = new Potion("Зелье здоровья", addHealth: 20);

            // Act
            player.UseItem(potion);

            // Assert
            Assert.Equal(50, player.Health); // Здоровье не должно измениться
        }

        [Fact]
        public void UpgradeItem_WithUpgradableItem_ShouldUpgradeItem()
        {
            // Arrange
            var player = new Player();
            var weapon = new Weapon("Меч", SlotType.RightArm, 10);
            player.AddItemToInventory(weapon);

            // Act
            player.UpgradeItem(weapon, 5);

            // Assert
            Assert.Equal(15, weapon.Damage);
        }

        [Fact]
        public void UpgradeItem_WhenItemNotUpgradable_ShouldDoNothing()
        {
            // Arrange
            var player = new Player();
            var item = new Mock<Item>().Object;
            player.AddItemToInventory(item);

            // Act
            var exception = Record.Exception(() => player.UpgradeItem(item, 5));

            // Assert
            Assert.Null(exception); // Не должно быть исключения
        }

        [Fact]
        public void UpgradeItem_WhenItemNotInInventory_ShouldNotUpgrade()
        {
            // Arrange
            var player = new Player();
            var weapon = new Weapon("Меч", SlotType.RightArm, 10);

            // Act
            player.UpgradeItem(weapon, 5);

            // Assert
            Assert.Equal(10, weapon.Damage); // Урон не должен измениться
        }
    }
}


