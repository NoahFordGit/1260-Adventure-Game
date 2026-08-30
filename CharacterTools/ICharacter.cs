using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal interface ICharacter
    {
        public void Attack(ICharacterDisplay display, ICharacter enemy, ICharacter? self = null);
        public void TakeDamage(int damage);
    }
}
