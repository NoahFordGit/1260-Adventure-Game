using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface ISorcererDisplay : IClassDisplay
    {
        public void SorcererMoveDisplay(Sorcerer sorcerer);
        public void DisplayMoveFireAttack(int damage);
        public void DisplayMoveIceAttack(int damage);
        public void DisplayMoveThunderAttack(int damage);
        public void DisplayMoveSorcUltimate(int damage);
    }
}
