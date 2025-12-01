using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class ArmourBuilder : EquippableItemBuilder
    {
        private int _defence = 1;
        public ArmourBuilder SetDefence(int defence)
        {
            _defence = defence;
            return this;
        }
        public Armour Build()
        {
            return new Armour(_name, _slotType, _defence);
        }
    }
}