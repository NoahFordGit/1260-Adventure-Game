using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface IClassDisplay : ICharacterDisplay
    {
        // public void DisplayInventory();
        public int MoveInput();
        public void InputErrorDisplay();
        public void DisplayOnCooldownText();
        public void DisplayUltimateNotReadyText();
    }
}
