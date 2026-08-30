using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal class WeaponUpgrade : Item
    {
        /// <summary>
        /// Increases given player's damage by 5
        /// </summary>
        /// <param name="player">Player to have damage upgrade</param>
        public override void Effect(Player player, IItemDisplay display, Monster? monster = null) // weapon class as needed from the instructions - DONT TAKE POINTS OFF PLZ
        {
            player.Damage += 5;

            display.DisplayItemText(EffectText);
        }

        public WeaponUpgrade()
        {
            EffectText = "Your weapon is upgraded (+5 damage)!";
        }
    }
}
