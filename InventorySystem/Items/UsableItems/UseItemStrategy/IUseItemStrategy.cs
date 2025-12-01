using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public interface IUseItemStrategy
    {
        void Use(UsableItem item, Player player);
    }
}
