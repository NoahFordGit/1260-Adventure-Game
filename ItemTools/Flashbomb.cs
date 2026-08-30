using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1260_Adventure_Game
{
    internal class Flashbomb : Item
    {
        /// <summary>
        /// Heals given player 60% of their health
        /// </summary>
        /// <param name="player">Player to be healed</param>
        public override void Effect(Player player, IItemDisplay display, Monster? monster)
        {
            if (monster != null)
                monster.StunDuration += 2;
        }

        public Flashbomb()
        {
            EffectText = "Stunned the monster for 2 turns!";
            AddInventoryText = "Flashbomb added to your inventory!";
            Name = "Flashbomb";
        }
    }
}
