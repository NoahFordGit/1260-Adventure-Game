using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal abstract class Item
    {
        public string Name { get; set; } = "";
        public string EffectText { get; set; } = "";
        public string AddInventoryText { get; set; } = "";
        public abstract void Effect(Player player, IItemDisplay display, Monster? monster = null);
    }
}
