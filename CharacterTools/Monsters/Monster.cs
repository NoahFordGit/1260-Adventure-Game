using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal abstract class Monster : ICharacter
    {
        protected Random rand = new Random();

        /// <summary>
        /// Text sprite used to display monster
        /// </summary>
        public string? Sprite { get; set; }

        /// <summary>
        /// Int representing current health of the monster
        /// </summary>
        public int CurrentHealth { get; set; }

        /// <summary>
        /// Int representing the maximum health of the monster
        /// </summary>
        public int MaxHealth { get; set; }

        /// <summary>
        /// Int representing the damage value of the monster
        /// </summary>
        public int Damage { get; set; }

        /// <summary>
        /// String representing the name of the monster
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// Int representing the stun duration on a monster
        /// </summary>
        public int StunDuration { get; set; } = 0;

        /// <summary>
        /// Abstract attack function to be used by subclasses
        /// </summary>
        public abstract void Attack(ICharacterDisplay display, ICharacter enemy, ICharacter? self = null);

        public bool CheckStun(int stunDuration, ICharacterDisplay display)
        {
            if (StunDuration > 0)
            {
                StunDuration--;
                display.DisplayStun(StunDuration);

                return true;
            }

            return false;
        }
        /// <summary>
        /// Virtual ultimate function to be used by subclasses
        /// </summary>
        /// <param name="display"></param>
        /// <param name="enemy"></param>
        public virtual void Ultimate(ICharacterDisplay display, ICharacter enemy) { }

        /// <summary>
        /// Function to reduce an amount of health from <see cref="CurrentHealth"/>
        /// </summary>
        /// <param name="damage">Amount to reduce from health</param>
        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
        }
    }
}
