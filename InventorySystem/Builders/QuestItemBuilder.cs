using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventorySystem
{
    public class QuestItemBuilder : UsableItemBuilder
    {
        private string _questName = string.Empty;
        public QuestItemBuilder SetQuestName(string questName)
        {
            _questName = questName;
            return this;
        }
        public QuestItem Build()
        {
            return new QuestItem(_name, _questName, _multipleUse = false);
        }
    }
}
