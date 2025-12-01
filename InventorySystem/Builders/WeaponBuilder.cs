using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class WeaponBuilder : EquippableItemBuilder
    {
        private int _damage = 1;
        public WeaponBuilder SetDamage(int damage)
        {
            _damage = damage;
            return this;
        }
        public Weapon Build()
        {
            return new Weapon(_name, _slotType, _damage);
        }
    }
}
