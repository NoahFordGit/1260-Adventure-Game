using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface ICombatDisplay
    {
        public void UIDisplay(Monster monster, Player player);
        public void WipeScreen();
        public void PlayerWinDisplay();
        public void PlayerLoseDisplay();
    }
}
