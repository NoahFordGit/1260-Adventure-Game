using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface IMonsterDisplay : ICharacterDisplay
    {
        public void DisplayAttack(int damage);
    }
}
