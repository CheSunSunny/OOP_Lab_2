using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class QuestItemStrategy : IUseItemStrategy
    {
        public void Use(UsableItem item, Player player)
        {
            if (item == null)
            {
                throw new Exception("Выберите предмет для использования");
            }
            if (player == null)
            {
                throw new Exception("Выберите, к кому применить предмет");
            }
            if (item is QuestItem questItem)
            {
                Console.WriteLine($"Предмет применён в квесте {questItem.QuestName}");
            }
        }
    }
}
