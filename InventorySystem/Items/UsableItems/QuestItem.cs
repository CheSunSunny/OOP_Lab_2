using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class QuestItem : UsableItem
    {
        public string QuestName { get; set; } = string.Empty;
        private IUseItemStrategy _strategy = new QuestItemStrategy();
        public QuestItem(string name, string questName, bool multipleUse)
        {
            Name = name;
            QuestName = questName;
            MultipleUse = multipleUse;
        }
        public override void Use(Player player)
        {
            _strategy.Use(this, player);
        }
        public override string GetInfo()
        {
            return $"Квестовый предмет: {Name}, квест: {QuestName}, использование: {(MultipleUse == true ? "многоразовое" : "одноразовое")}";
        }
    }
}
