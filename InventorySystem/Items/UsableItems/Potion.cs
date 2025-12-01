using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class Potion : UsableItem, IUpgradable
    {
        public int AddHealth { get; private set; }
        public int AddMana { get; private set; }
        public int AddStrength { get; private set; }
        private IUseItemStrategy _strategy = new PotionStrategy();
        public Potion(string name, int addHealth = 0, int addMana = 0, int addStrength = 0)
        {
            Name = name;
            AddHealth = addHealth;
            AddMana = addMana;
            AddStrength = addStrength;
            MultipleUse = false;
        }
        public override void Use(Player player)
        {
            _strategy.Use(this, player);
        }
        public override string GetInfo()
        {
            return $"Зелье: {Name}, здоровье: +{AddHealth}, мана: +{AddMana}, сила: +{AddStrength}";
        }
        public void Upgrade(int amount)
        {
            AddHealth += amount;
            AddMana += amount;
            AddStrength += amount;
        }
    }
}
