using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal class HealthUpgrade : Item
    {
        /// <summary>
        /// Increases given players max health by 20
        /// </summary>
        /// <param name="player">Player to have health upgraded</param>
        public override void Effect(Player player, IItemDisplay display, Monster? monster = null)
        {
            player.MaxHealth += 20;

            display.DisplayItemText(EffectText);
        }

        public HealthUpgrade() : base()
        {
            EffectText = "Your maximum health is increased (+20 Health)!";
        }
    }
}
