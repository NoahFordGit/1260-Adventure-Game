using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface ICharacterDisplay
    {
        public void DisplayInventory(List<Item> items, Player player, IItemDisplay display, Monster? monster);
        public void DisplayStun(int turns);
        public void WinGame();
    }
}
