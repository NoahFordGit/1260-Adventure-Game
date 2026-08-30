using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal class Trap : Item
    {
        /// <summary>
        /// Trap the reduces player health by 30% of their max
        /// </summary>
        /// <param name="player"></param>
        public override void Effect(Player player, IItemDisplay display, Monster? monster = null)
        {
            player.TakeDamage((int)(.3 * player.MaxHealth)); // takes 30% of player max HP
            if (player.CurrentHealth <= 0)
            {
                player.CurrentHealth = 1;
            }

            display.DisplayItemText(EffectText);
        }

        public Trap()
        {
            EffectText = "You fall in the trap and lose 30% of your HP!";
        }
    }
}
