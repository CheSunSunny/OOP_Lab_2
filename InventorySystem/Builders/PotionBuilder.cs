using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class PotionBuilder : UsableItemBuilder
    {
        private int _addHealth;
        private int _addMana;
        private int _addStrength;
        public PotionBuilder SetAddHealth(int addHealth)
        {
            _addHealth = addHealth;
            return this;
        }
        public PotionBuilder SetAddMana(int addMana)
        {
            _addMana = addMana;
            return this;
        }
        public PotionBuilder SetAddStrength(int addStrength)
        {
            _addStrength = addStrength;
            return this;
        }
        public Potion Build()
        {
            return new Potion(_name, _addHealth, _addMana, _addStrength);
        }
    }
}
